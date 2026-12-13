using System.Runtime.CompilerServices;
using Raski.Models;

namespace Raski.Services;

public interface IErrorReportingService
{
    /// <summary>Starts receiving JavaScript errors, including those captured before Blazor started.</summary>
    Task InitializeAsync(CancellationToken ct = default);

    /// <summary>
    /// Reports an exception that was caught and shown to the user. Never throws. The caller's
    /// component and method are recorded so the same failure groups together.
    /// </summary>
    void Report(Exception exception, [CallerMemberName] string member = "", [CallerFilePath] string file = "");

    /// <summary>Reports an exception nobody caught. Never throws.</summary>
    void ReportUnhandled(Exception exception, string context);

    /// <summary>Errors reported since <paramref name="since"/>, grouped and most frequent first. Global admins only.</summary>
    Task<IReadOnlyList<ErrorGroup>> GetGroupsAsync(DateTimeOffset since, CancellationToken ct = default);

    /// <summary>Marks an error as fixed in the version that is live now.</summary>
    Task<ErrorResolution> ResolveAsync(string fingerprint, CancellationToken ct = default);

    Task ReopenAsync(string fingerprint, CancellationToken ct = default);

    /// <summary>Deletes every occurrence of an error, not only those in the loaded period.</summary>
    Task DeleteAsync(string fingerprint, CancellationToken ct = default);
}
