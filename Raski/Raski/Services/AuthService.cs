using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Krona.Groups.Services;
using LifeHub.Identity.Services;
using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

// The error reporting service depends on this one, so background failures are logged instead;
// ErrorReportingLoggerProvider forwards them to /admin/fel.
public sealed class AuthService(
    FirebaseInterop interop,
    IParticipantLinker participantLinker,
    IProfileService sharedProfiles,
    ILogger<AuthService> logger) : IAuthService, IAsyncDisposable
{
    private DotNetObjectReference<AuthService>? _selfRef;
    private string? _listenerHandle;
    private bool _initialized;

    // Bumped on every auth state change so background work for an earlier user is discarded.
    private int _signInGeneration;

    public UserProfile? Current { get; private set; }

    public bool IsInitialized { get; private set; }

    public bool IsProfileConfirmed { get; private set; }

    public event Action? StateChanged;

    public event Action? MembershipsChanged;

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        _selfRef = DotNetObjectReference.Create(this);

        // Pick up a pending redirect sign-in before subscribing to state changes.
        try
        {
            await interop.InvokeAsync<FirebaseUser?>("completeRedirectSignIn", ct);
        }
        catch (JSException)
        {
            // No pending redirect, or the provider rejected it. The state listener decides.
        }

        _listenerHandle = await interop.InvokeAsync<string>(
            "listenToAuthState", ct, _selfRef, nameof(OnAuthStateChangedAsync));
    }

    /// <summary>
    /// Lets the user in as soon as the profile is known: from the local cache for a returning user,
    /// otherwise from the server. Saving the profile and claiming invitations run afterwards.
    /// </summary>
    [JSInvokable]
    public async Task OnAuthStateChangedAsync(FirebaseUser? user)
    {
        var generation = ++_signInGeneration;
        IsProfileConfirmed = false;

        if (user is null)
        {
            Current = null;
            Publish();
            return;
        }

        var cached = await interop.GetCachedDocumentAsync<UserDocument>(UserPath(user));
        var cachedProfile = cached is null ? null : BuildProfile(user, cached);

        if (generation != _signInGeneration)
        {
            return;
        }

        // A cache that asks for onboarding may be stale from another device, so the server decides.
        if (cachedProfile is { NeedsOnboarding: false })
        {
            Current = cachedProfile;
            await interop.MarkStartupAsync("profil från cache");
            Publish();
            _ = CompleteSignInAsync(user, generation, confirmed: null);
            return;
        }

        var existing = await interop.GetDocumentAsync<UserDocument>(UserPath(user));
        var profile = BuildProfile(user, existing);

        if (existing is null)
        {
            // First sign-in: the document must exist before onboarding writes to it.
            await SaveUserDocumentAsync(user, profile, isNew: true);
        }

        if (generation != _signInGeneration)
        {
            return;
        }

        Current = profile;
        IsProfileConfirmed = true;
        await interop.MarkStartupAsync("profil från server");
        Publish();
        _ = CompleteSignInAsync(user, generation, confirmed: existing is null ? null : profile);
    }

    public Task SignInWithGoogleAsync() =>
        interop.InvokeAsync<FirebaseUser?>("signInWithGoogle", CancellationToken.None);

    public Task RenderGoogleButtonAsync(Microsoft.AspNetCore.Components.ElementReference element, object callbackTarget) =>
        interop.InvokeVoidAsync("renderGoogleButton", CancellationToken.None, element, interop.Options.GoogleClientId, callbackTarget);

    public async Task SignOutAsync()
    {
        await interop.InvokeVoidAsync("signOut", CancellationToken.None);
        _signInGeneration++;
        IsProfileConfirmed = false;
        Current = null;
        StateChanged?.Invoke();
    }

    public void UpdateCachedProfile(Action<UserProfile> update)
    {
        if (Current is null)
        {
            return;
        }

        update(Current);
        StateChanged?.Invoke();
    }

    private void Publish()
    {
        IsInitialized = true;
        StateChanged?.Invoke();
    }

    private static string UserPath(FirebaseUser user) => $"users/{user.Uid}";

    /// <summary>
    /// Runs after the user is let in. <paramref name="confirmed"/> is the profile already read from
    /// the server, or null when it still has to be read (cached profile) or was just created.
    /// </summary>
    private async Task CompleteSignInAsync(FirebaseUser user, int generation, UserProfile? confirmed)
    {
        try
        {
            if (!IsProfileConfirmed)
            {
                var existing = await interop.GetDocumentAsync<UserDocument>(UserPath(user));

                if (generation != _signInGeneration || Current is null)
                {
                    return;
                }

                confirmed = BuildProfile(user, existing);
                CopyStoredFields(confirmed, Current);
                IsProfileConfirmed = true;
                await interop.MarkStartupAsync("profil bekräftad");
                StateChanged?.Invoke();

                if (existing is null)
                {
                    await SaveUserDocumentAsync(user, confirmed, isNew: true);
                    confirmed = null;
                }
            }

            if (confirmed is not null)
            {
                await SaveUserDocumentAsync(user, confirmed, isNew: false);
                await interop.MarkStartupAsync("profil sparad");
            }

            if (generation != _signInGeneration || Current is null)
            {
                return;
            }

            await EnsureSharedProfileAsync(user);

            var joinedByInvite = await ClaimInviteAsync(Current);
            var joinedPending = await ClaimPendingMembershipsAsync(Current);
            await interop.MarkStartupAsync("inbjudningar");

            await LinkKronaParticipantsAsync(Current);

            if ((joinedByInvite || joinedPending) && generation == _signInGeneration)
            {
                MembershipsChanged?.Invoke();
            }

            await interop.LogStartupAsync();
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not JSDisconnectedException)
        {
            logger.LogError(ex, "Kunde inte slutföra inloggningen i bakgrunden.");
        }
    }

    /// <summary>
    /// Creates the profile shared with the other LifeHub apps (B-138) or brings it up to date with the sign-in.
    /// Failing here must not stop the sign-in, and it is tried again at the next one.
    /// </summary>
    private async Task EnsureSharedProfileAsync(FirebaseUser user)
    {
        try
        {
            // The sign-in's own name, never the e-mail the name falls back to in Raski, since it is public.
            await sharedProfiles.EnsureAsync(user.Uid, user.DisplayName, user.Email);
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not JSDisconnectedException)
        {
            logger.LogWarning(ex, "Kunde inte uppdatera den gemensamma profilen.");
        }
    }

    /// <summary>
    /// Joins the Krona groups (B-057) the user was added to by e-mail, e.g. a trip's costs. Failing here must not
    /// stop the sign-in, and it is tried again at the next one.
    /// </summary>
    private async Task LinkKronaParticipantsAsync(UserProfile profile)
    {
        try
        {
            await participantLinker.LinkAsync(profile.Uid, profile.Email, profile.EmailVerified);
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not JSDisconnectedException)
        {
            logger.LogWarning(ex, "Kunde inte koppla kontot till deltagare i Krona.");
        }
    }

    private static UserProfile BuildProfile(FirebaseUser user, UserDocument? existing)
    {
        var profile = existing?.ToModel() ?? new UserProfile { OnboardingVersion = 1 };

        profile.Uid = user.Uid;
        profile.DisplayName = string.IsNullOrWhiteSpace(user.DisplayName) ? user.Email : user.DisplayName;
        profile.Email = user.Email;
        profile.PhotoUrl = user.PhotoUrl;
        profile.EmailVerified = user.EmailVerified;
        profile.OnboardingCompleted = existing is not null && (existing.OnboardingCompleted ?? true);

        return profile;
    }

    // Updates the profile in place, since components may hold on to the instance.
    private static void CopyStoredFields(UserProfile from, UserProfile to)
    {
        to.Theme = from.Theme;
        to.Phone = from.Phone;
        to.IsGlobalAdmin = from.IsGlobalAdmin;
        to.Allergies = from.Allergies;
        to.Alcohol = from.Alcohol;
        to.OnboardingCompleted = from.OnboardingCompleted;
        to.OnboardingVersion = from.OnboardingVersion;
        to.LastSeenVersion = from.LastSeenVersion;
        to.CreatedAt = from.CreatedAt;
        to.LastLoginAt = from.LastLoginAt;
    }

    /// <summary>Creates users/{uid} on first sign-in and refreshes the denormalized profile fields.</summary>
    private Task SaveUserDocumentAsync(FirebaseUser user, UserProfile profile, bool isNew)
    {
        // Built as a dictionary so createdAt is only written once; a null value
        // would otherwise clear the existing field on a merging write.
        var data = new Dictionary<string, object?>
        {
            ["displayName"] = profile.DisplayName,
            ["email"] = profile.Email,
            ["photoUrl"] = profile.PhotoUrl,
            ["theme"] = profile.Theme,
            ["lastLoginAt"] = FirestoreFormat.UtcNow(),
            ["updatedAt"] = FirestoreFormat.UtcNow()
        };

        if (isNew)
        {
            data["createdAt"] = FirestoreFormat.UtcNow();
            data["onboardingCompleted"] = false;
        }

        return interop.SetDocumentAsync(UserPath(user), data);
    }

    /// <summary>
    /// Firestore rules cannot resolve a uid from an email, so invitations are stored per
    /// email address under invites/{email}/trips/{tripId}. On first sign-in the invited
    /// user adds their own uid to the trip, which the rules permit while the invite exists.
    /// </summary>
    private async Task<bool> ClaimInviteAsync(UserProfile profile)
    {
        if (string.IsNullOrWhiteSpace(profile.Email))
        {
            return false;
        }

        var emailKey = profile.Email.ToLowerInvariant();
        var joined = false;

        try
        {
            var invites = await interop.QueryAsync<InviteDocument>($"invites/{emailKey}/trips");

            foreach (var invite in invites.Where(i => !string.IsNullOrEmpty(i.TripId)))
            {
                // The membership document carries the denormalized profile used when rendering.
                await interop.SetDocumentAsync($"trips/{invite.TripId}/members/{profile.Uid}", new
                {
                    displayName = profile.DisplayName,
                    email = profile.Email,
                    photoUrl = profile.PhotoUrl,
                    role = MemberRoles.Member,
                    alcohol = profile.Alcohol?.ToFirestore()
                });

                // memberUids drives the "my trips" array-contains query and the security rules.
                await interop.AddToArrayAsync($"trips/{invite.TripId}", "memberUids", profile.Uid);

                joined = true;

                await interop.DeleteDocumentAsync($"invites/{emailKey}/trips/{invite.Id}");
            }
        }
        catch (JSException)
        {
            // Invitations are best-effort; a rules rejection must not block sign-in.
        }

        return joined;
    }

    /// <summary>
    /// Participants added without an account are stored as trips/{tripId}/members/pending-{email}
    /// and listed in the trip's pendingEmails. On sign-in the user joins each such trip, takes
    /// over the pending member document and any responsibilities assigned to it.
    /// </summary>
    private async Task<bool> ClaimPendingMembershipsAsync(UserProfile profile)
    {
        if (string.IsNullOrWhiteSpace(profile.Email))
        {
            return false;
        }

        var emailKey = profile.Email.ToLowerInvariant();
        var pendingId = TripMember.PendingId(emailKey);
        var joined = false;

        List<TripDocument> trips;

        try
        {
            trips = await interop.QueryAsync<TripDocument>("trips", new FirestoreQuery
            {
                Where = [FirestoreFilter.ArrayContains("pendingEmails", emailKey)]
            });
        }
        catch (JSException)
        {
            return false;
        }

        foreach (var trip in trips.Where(t => string.IsNullOrEmpty(t.DeletedAt)))
        {
            try
            {
                // Joining first grants member access to the rest of the trip.
                await interop.AddToArrayAsync($"trips/{trip.Id}", "memberUids", profile.Uid);
                joined = true;

                await interop.SetDocumentAsync($"trips/{trip.Id}/members/{profile.Uid}", new
                {
                    displayName = profile.DisplayName,
                    email = profile.Email,
                    photoUrl = profile.PhotoUrl,
                    role = MemberRoles.Member,
                    alcohol = profile.Alcohol?.ToFirestore()
                });

                await ReassignMealResponsibilitiesAsync($"trips/{trip.Id}/meals", pendingId, profile.Uid, profile.DisplayName);
                await ReassignResponsibilitiesAsync<BringItemDocument>($"trips/{trip.Id}/bringItems", d => d.Id, pendingId, profile.Uid, profile.DisplayName);

                await interop.DeleteDocumentAsync($"trips/{trip.Id}/members/{pendingId}");
                await interop.RemoveFromArrayAsync($"trips/{trip.Id}", "pendingEmails", emailKey);
            }
            catch (JSException)
            {
                // Best-effort per trip; a failure must not block sign-in or other trips.
            }
        }

        return joined;
    }

    private async Task ReassignResponsibilitiesAsync<T>(string collectionPath, Func<T, string> idOf, string fromUid, string toUid, string? toName)
    {
        var documents = await interop.QueryAsync<T>(collectionPath, new FirestoreQuery
        {
            Where = [FirestoreFilter.Equal("responsibleUid", fromUid)]
        });

        foreach (var document in documents)
        {
            await interop.UpdateDocumentAsync($"{collectionPath}/{idOf(document)}", new
            {
                responsibleUid = toUid,
                responsibleName = toName ?? ""
            });
        }
    }

    // Meals can have several responsibles in a list, which can't be queried on a single uid.
    private async Task ReassignMealResponsibilitiesAsync(string collectionPath, string fromUid, string toUid, string? toName)
    {
        var documents = await interop.QueryAsync<MealDocument>(collectionPath, new FirestoreQuery());

        foreach (var document in documents)
        {
            var responsibles = MealResponsible.FromStored(
                document.Responsibles?.Select(r => r.ToModel()), document.ResponsibleUid, document.ResponsibleName);

            if (!responsibles.Any(r => r.Uid == fromUid))
            {
                continue;
            }

            var updated = responsibles
                .Select(r => r.Uid == fromUid ? new MealResponsible(toUid, toName ?? "") : r)
                .DistinctBy(r => r.Key)
                .Select(r => new { uid = r.Uid, name = r.Name })
                .ToArray();

            await interop.UpdateDocumentAsync($"{collectionPath}/{document.Id}", new
            {
                responsibleUid = updated[0].uid,
                responsibleName = updated[0].name,
                responsibles = updated
            });
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_listenerHandle is not null)
        {
            await interop.UnsubscribeAsync(_listenerHandle);
        }

        _selfRef?.Dispose();
    }
}

/// <summary>Auth payload as returned by firebase-interop.js.</summary>
public sealed class FirebaseUser
{
    [JsonPropertyName("uid")] public string Uid { get; set; } = "";
    [JsonPropertyName("displayName")] public string DisplayName { get; set; } = "";
    [JsonPropertyName("email")] public string Email { get; set; } = "";
    [JsonPropertyName("photoUrl")] public string PhotoUrl { get; set; } = "";
    [JsonPropertyName("emailVerified")] public bool EmailVerified { get; set; }
}
