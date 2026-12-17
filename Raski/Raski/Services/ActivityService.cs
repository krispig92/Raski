using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

/// <summary>
/// Entries are written by the client next to each change, in trips/{tripId}/activity. They are
/// written after the change and never block or fail it.
/// </summary>
public sealed class ActivityService(
    FirebaseInterop interop,
    IAuthService authService,
    IErrorReportingService errorReporting) : IActivityService
{
    private const string CollectionId = "activity";

    private sealed record TripInfo(string Name, DateOnly EndDate);

    private readonly Dictionary<string, TripInfo> _trips = new(StringComparer.Ordinal);

    private static string CollectionPath(string tripId) => $"trips/{tripId}/{CollectionId}";

    public void Log(string tripId, params ActivityDraft[] drafts) =>
        Log(tripId, () => Task.FromResult<IEnumerable<ActivityDraft>>(drafts));

    public void Log(string tripId, Func<Task<IEnumerable<ActivityDraft>>> build)
    {
        if (Start(tripId) is { } actor)
        {
            _ = WriteAsync(tripId, actor, FirestoreFormat.UtcNow(), build);
        }
    }

    public Task LogNowAsync(string tripId, params ActivityDraft[] drafts) =>
        Start(tripId) is { } actor
            ? WriteAsync(tripId, actor, FirestoreFormat.UtcNow(), () => Task.FromResult<IEnumerable<ActivityDraft>>(drafts))
            : Task.CompletedTask;

    public void ForgetTrip(string tripId) => _trips.Remove(tripId);

    public async Task<IReadOnlyList<ActivityEntry>> GetRecentAsync(string? tripId, int limit, CancellationToken ct = default)
    {
        var query = new FirestoreQuery { OrderBy = "createdAt", Descending = true, Limit = limit };

        var documents = string.IsNullOrEmpty(tripId)
            ? await interop.QueryCollectionGroupAsync<ActivityDocument>(CollectionId, query, ct)
            : await interop.QueryAsync<ActivityDocument>(CollectionPath(tripId), query, ct);

        return [.. documents.Select(d => d.ToModel()).OrderByDescending(e => e.CreatedAt)];
    }

    public async Task<int> DeleteExpiredAsync(CancellationToken ct = default)
    {
        var today = FirestoreFormat.ToIso(DateOnly.FromDateTime(DateTime.Now));

        var expired = await interop.QueryCollectionGroupAsync<ActivityDocument>(CollectionId, new FirestoreQuery
        {
            Where = [FirestoreFilter.LessThan("expireAt", today)]
        }, ct);

        var paths = expired
            .Where(d => !string.IsNullOrEmpty(d.TripId))
            .Select(d => $"{CollectionPath(d.TripId!)}/{d.Id}")
            .ToList();

        if (paths.Count > 0)
        {
            await interop.BatchDeleteAsync(paths, ct);
        }

        return paths.Count;
    }

    private UserProfile? Start(string tripId) =>
        string.IsNullOrEmpty(tripId) ? null : authService.Current;

    private async Task WriteAsync(string tripId, UserProfile actor, string createdAt, Func<Task<IEnumerable<ActivityDraft>>> build)
    {
        try
        {
            var drafts = (await build()).ToList();

            if (drafts.Count == 0)
            {
                return;
            }

            var trip = await GetTripAsync(tripId);

            // Kept a month after the trip; the admin view deletes them after that, since TTL
            // policies need a paid plan. A date without a trip end keeps them a year.
            var expireAt = trip.EndDate == default
                ? DateOnly.FromDateTime(DateTime.Now).AddYears(1)
                : trip.EndDate.AddMonths(1);

            var documents = drafts.Select(d => new Dictionary<string, object?>
            {
                ["tripId"] = tripId,
                ["tripName"] = trip.Name,
                ["type"] = d.Type,
                ["actorUid"] = actor.Uid,
                ["actorName"] = string.IsNullOrWhiteSpace(actor.DisplayName) ? actor.Email : actor.DisplayName,
                ["createdAt"] = createdAt,
                ["expireAt"] = FirestoreFormat.ToIso(expireAt),
                ["targetId"] = d.TargetId,
                ["targetName"] = d.TargetName.Trim(),
                ["context"] = d.Context.Trim(),
                ["items"] = d.Items?.Select(i => i.Trim()).Where(i => i.Length > 0).ToArray() ?? []
            });

            await interop.AddDocumentsAsync(CollectionPath(tripId), documents);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            errorReporting.Report(ex);
        }
    }

    private async Task<TripInfo> GetTripAsync(string tripId)
    {
        if (_trips.TryGetValue(tripId, out var cached))
        {
            return cached;
        }

        var document = await interop.TryGetDocumentPreferCacheAsync<TripDocument>($"trips/{tripId}");
        var trip = new TripInfo(document?.Name ?? "", FirestoreFormat.ParseDate(document?.EndDate));
        _trips[tripId] = trip;
        return trip;
    }
}
