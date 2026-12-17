using Raski.Models;

namespace Raski.Services;

/// <summary>The activity log (B-098): what participants have done on a trip.</summary>
public interface IActivityService
{
    /// <summary>Logs in the background as the signed-in user. Failures are reported, never thrown.</summary>
    void Log(string tripId, params ActivityDraft[] drafts);

    /// <summary>
    /// Like <see cref="Log(string, ActivityDraft[])"/>, but the drafts are built in the background,
    /// so lookups such as names do not delay the change itself.
    /// </summary>
    void Log(string tripId, Func<Task<IEnumerable<ActivityDraft>>> build);

    /// <summary>Logs and waits, for changes after which the user may no longer write to the trip.</summary>
    Task LogNowAsync(string tripId, params ActivityDraft[] drafts);

    /// <summary>Drops the cached trip name and end date after the trip has changed.</summary>
    void ForgetTrip(string tripId);

    /// <summary>The newest entries, for one trip or all trips. Global admins only.</summary>
    Task<IReadOnlyList<ActivityEntry>> GetRecentAsync(string? tripId, int limit, CancellationToken ct = default);

    /// <summary>Deletes entries kept past a month after their trip ended. Returns how many. Global admins only.</summary>
    Task<int> DeleteExpiredAsync(CancellationToken ct = default);
}
