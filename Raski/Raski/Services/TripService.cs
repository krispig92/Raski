using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

public sealed class TripService(FirebaseInterop interop, IAuthService authService, IActivityService activity) : ITripService
{
    private string CurrentUid =>
        authService.Current?.Uid ?? throw new InvalidOperationException("Ingen användare är inloggad.");

    public async Task<IReadOnlyList<Trip>> GetMyTripsAsync(CancellationToken ct = default)
    {
        // Only filter server-side: combining array-contains with orderBy on another
        // field would require a composite index, so the sort happens here instead.
        var query = new FirestoreQuery
        {
            Where = [FirestoreFilter.ArrayContains("memberUids", CurrentUid)]
        };

        var documents = await interop.QueryAsync<TripDocument>("trips", query, ct);
        return documents.Select(d => d.ToModel()).Where(t => !t.IsDeleted).OrderBy(t => t.StartDate).ToList();
    }

    public async Task<Trip?> GetAsync(string tripId, CancellationToken ct = default)
    {
        var document = await interop.GetDocumentAsync<TripDocument>($"trips/{tripId}", ct);
        var trip = document?.ToModel();
        return trip is { IsDeleted: false } ? trip : null;
    }

    public async Task DeleteAsync(string tripId, CancellationToken ct = default)
    {
        await interop.UpdateDocumentAsync($"trips/{tripId}", new
        {
            deletedAt = FirestoreFormat.UtcNow(),
            deletedBy = CurrentUid
        }, ct);

        activity.Log(tripId, async () =>
        {
            var trip = await interop.TryGetDocumentPreferCacheAsync<TripDocument>($"trips/{tripId}");
            return [new ActivityDraft(ActivityTypes.TripDeleted, tripId, trip?.Name ?? "")];
        });
    }

    public async Task<string> CreateAsync(Trip trip, CancellationToken ct = default)
    {
        var uid = CurrentUid;
        var profile = authService.Current!;

        var tripId = await interop.AddDocumentAsync("trips", new
        {
            name = trip.Name,
            destination = trip.Destination,
            destinationUrl = trip.DestinationUrl ?? "",
            accommodationUrl = trip.AccommodationUrl ?? "",
            accommodationPhone = trip.AccommodationPhone ?? "",
            startDate = FirestoreFormat.ToIso(trip.StartDate),
            endDate = FirestoreFormat.ToIso(trip.EndDate),
            notes = trip.Notes ?? "",
            breakfastOnFirstDay = trip.BreakfastOnFirstDay,
            breakfastOnLastDay = trip.BreakfastOnLastDay,
            ownerUid = uid,
            memberUids = new[] { uid },
            createdAt = FirestoreFormat.UtcNow()
        }, ct);

        // The owner is also a member so the overview and rules treat them uniformly.
        await interop.SetDocumentAsync($"trips/{tripId}/members/{uid}", new
        {
            displayName = profile.DisplayName,
            email = profile.Email,
            photoUrl = profile.PhotoUrl,
            role = MemberRoles.Admin,
            alcohol = profile.Alcohol?.ToFirestore()
        }, ct: ct);

        activity.Log(tripId, new ActivityDraft(ActivityTypes.TripCreated, tripId, trip.Name));
        return tripId;
    }

    public async Task UpdateAsync(Trip trip, CancellationToken ct = default)
    {
        var path = $"trips/{trip.Id}";
        var before = (await interop.TryGetDocumentPreferCacheAsync<TripDocument>(path, ct))?.ToModel();

        await interop.UpdateDocumentAsync(path, new
        {
            name = trip.Name,
            destination = trip.Destination,
            destinationUrl = trip.DestinationUrl ?? "",
            accommodationUrl = trip.AccommodationUrl ?? "",
            accommodationPhone = trip.AccommodationPhone ?? "",
            startDate = FirestoreFormat.ToIso(trip.StartDate),
            endDate = FirestoreFormat.ToIso(trip.EndDate),
            notes = trip.Notes ?? "",
            breakfastOnFirstDay = trip.BreakfastOnFirstDay,
            breakfastOnLastDay = trip.BreakfastOnLastDay
        }, ct);

        activity.ForgetTrip(trip.Id);

        if (before is not null && ChangedFields(before, trip) is { Count: > 0 } fields)
        {
            activity.Log(trip.Id, new ActivityDraft(ActivityTypes.TripUpdated, trip.Id, trip.Name, Items: fields));
        }
    }

    private static List<string> ChangedFields(Trip before, Trip after)
    {
        static bool Differs(string? a, string? b) => (a ?? "").Trim() != (b ?? "").Trim();

        var fields = new List<string>();

        if (Differs(before.Name, after.Name))
        {
            fields.Add("namn");
        }

        if (Differs(before.Destination, after.Destination) || Differs(before.DestinationUrl, after.DestinationUrl))
        {
            fields.Add("resmål");
        }

        if (before.StartDate != after.StartDate || before.EndDate != after.EndDate)
        {
            fields.Add("datum");
        }

        if (before.BreakfastOnFirstDay != after.BreakfastOnFirstDay || before.BreakfastOnLastDay != after.BreakfastOnLastDay)
        {
            fields.Add("frukostdagar");
        }

        if (Differs(before.AccommodationUrl, after.AccommodationUrl) || Differs(before.AccommodationPhone, after.AccommodationPhone))
        {
            fields.Add("boende");
        }

        if (Differs(before.Notes, after.Notes))
        {
            fields.Add("anteckningar");
        }

        return fields;
    }

    public async Task<IReadOnlyList<TripMember>> GetMembersAsync(string tripId, CancellationToken ct = default)
    {
        var documents = await interop.QueryAsync<TripMemberDocument>($"trips/{tripId}/members", ct: ct);
        return documents.Select(d => d.ToModel()).ToList();
    }

    public async Task<bool> AddMemberAsync(string tripId, string email, string? displayName = null, CancellationToken ct = default)
    {
        var emailKey = email.Trim().ToLowerInvariant();

        if (emailKey.Length == 0)
        {
            return false;
        }

        _ = await GetAsync(tripId, ct)
            ?? throw new InvalidOperationException("Resan hittades inte.");

        // Look for an existing account so the member can be added straight away.
        var matches = await interop.QueryAsync<UserDocument>("users", new FirestoreQuery
        {
            Where = [FirestoreFilter.Equal("email", emailKey)],
            Limit = 1
        }, ct);

        var existing = matches.FirstOrDefault();

        if (existing is not null)
        {
            await interop.SetDocumentAsync($"trips/{tripId}/members/{existing.Id}", new
            {
                displayName = existing.DisplayName ?? existing.Email ?? "",
                email = existing.Email ?? emailKey,
                photoUrl = existing.PhotoUrl ?? "",
                role = MemberRoles.Member,
                alcohol = AlcoholPreferenceExtensions.ParseAlcoholPreference(existing.Alcohol)?.ToFirestore()
            }, ct: ct);

            await interop.AddToArrayAsync($"trips/{tripId}", "memberUids", existing.Id, ct);
            activity.Log(tripId, new ActivityDraft(ActivityTypes.MemberAdded, existing.Id,
                string.IsNullOrWhiteSpace(existing.DisplayName) ? existing.Email ?? emailKey : existing.DisplayName));
            return true;
        }

        // Without an account the participant is stored under a pending id so they can
        // be shown and given responsibilities. pendingEmails lets them find and claim
        // the trip on sign-in, since Firestore rules cannot map an email to a uid.
        var name = displayName?.Trim();

        await interop.SetDocumentAsync($"trips/{tripId}/members/{TripMember.PendingId(emailKey)}", new
        {
            displayName = string.IsNullOrEmpty(name) ? emailKey : name,
            email = emailKey,
            photoUrl = "",
            role = MemberRoles.Member
        }, ct: ct);

        await interop.AddToArrayAsync($"trips/{tripId}", "pendingEmails", emailKey, ct);

        activity.Log(tripId, new ActivityDraft(
            ActivityTypes.MemberAdded, TripMember.PendingId(emailKey), string.IsNullOrEmpty(name) ? emailKey : name));
        return false;
    }

    public Task SetMyAlcoholAsync(string tripId, AlcoholPreference preference, CancellationToken ct = default) =>
        interop.UpdateDocumentAsync($"trips/{tripId}/members/{CurrentUid}", new
        {
            alcohol = preference.ToFirestore()
        }, ct);

    public Task SetCostSplitGroupAsync(string tripId, string? groupId, bool includesChildren, CancellationToken ct = default) =>
        interop.UpdateDocumentAsync($"trips/{tripId}", new
        {
            costSplitGroupId = groupId ?? "",
            costSplitIncludesChildren = groupId is not null && includesChildren
        }, ct);

    public Task SetCanManagePoliciesAsync(string tripId, string uid, bool canManage, CancellationToken ct = default) =>
        interop.UpdateDocumentAsync($"trips/{tripId}/members/{uid}", new
        {
            canManagePolicies = canManage
        }, ct);

    public async Task RemoveMemberAsync(string tripId, string uid, CancellationToken ct = default)
    {
        // Logged first: someone who removes themselves can no longer write to the trip afterwards.
        var member = await interop.TryGetDocumentPreferCacheAsync<TripMemberDocument>($"trips/{tripId}/members/{uid}", ct);
        await activity.LogNowAsync(tripId, new ActivityDraft(
            ActivityTypes.MemberRemoved, uid,
            string.IsNullOrWhiteSpace(member?.DisplayName) ? member?.Email ?? "" : member.DisplayName));

        if (TripMember.IsPendingId(uid))
        {
            await interop.RemoveFromArrayAsync($"trips/{tripId}", "pendingEmails", uid[TripMember.PendingPrefix.Length..], ct);
        }
        else
        {
            await interop.RemoveFromArrayAsync($"trips/{tripId}", "memberUids", uid, ct);
        }

        await interop.DeleteDocumentAsync($"trips/{tripId}/members/{uid}", ct);
    }
}
