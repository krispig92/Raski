using Raski.Services;

namespace Raski.Models;

public enum ErrorSource
{
    /// <summary>An exception nobody caught, e.g. thrown while rendering a component.</summary>
    Unhandled,

    /// <summary>An exception a component caught and showed as a message to the user.</summary>
    Caught,

    /// <summary>A JavaScript error or unhandled promise rejection.</summary>
    JavaScript
}

public enum ErrorCategory
{
    App,

    /// <summary>A request that never reached the server, e.g. while wifi or VPN reconnects. Says nothing about Raski.</summary>
    Network
}

/// <summary>One occurrence of an error, as stored in <c>errorReports</c>.</summary>
public sealed class ErrorReport
{
    public string Id { get; set; } = "";
    public string Fingerprint { get; set; } = "";
    public ErrorSource Source { get; set; }
    public ErrorCategory Category { get; set; }
    public string Type { get; set; } = "";
    public string Message { get; set; } = "";
    public string Stack { get; set; } = "";
    public string Context { get; set; } = "";
    public string Route { get; set; } = "";
    public string Version { get; set; } = "";
    public string UserAgent { get; set; } = "";
    public string Uid { get; set; } = "";
    public DateTimeOffset? CreatedAt { get; set; }
}

/// <summary>All occurrences of the same error within the requested period, newest first.</summary>
public sealed class ErrorGroup
{
    public required string Fingerprint { get; init; }
    public required IReadOnlyList<ErrorReport> Occurrences { get; init; }
    public ErrorResolution? Resolution { get; init; }

    public ErrorReport Latest => Occurrences[0];
    public int Count => Occurrences.Count;
    public bool IsNetwork => Latest.Category == ErrorCategory.Network;
    public int UserCount => Occurrences.Select(o => o.Uid).Distinct().Count();
    public DateTimeOffset? FirstSeen => Occurrences[^1].CreatedAt;
    public DateTimeOffset? LastSeen => Latest.CreatedAt;

    public IReadOnlyList<string> Versions =>
        [.. Occurrences.Select(o => o.Version).Distinct().OrderByDescending(VersionKey)];

    /// <summary>
    /// Marked as fixed and not seen since in the version that was live when it was marked, or a later one.
    /// Older clients that have not updated yet do not reopen it.
    /// </summary>
    public bool IsResolved => Resolution is { } resolution && !Occurrences.Any(o => ReopensResolution(o, resolution));

    /// <summary>Marked as fixed, but has occurred again in the fixed version or a later one.</summary>
    public bool IsRecurring => Resolution is not null && !IsResolved;

    private static bool ReopensResolution(ErrorReport occurrence, ErrorResolution resolution) =>
        occurrence.CreatedAt > resolution.ResolvedAt
        && VersionKey(occurrence.Version) >= VersionKey(resolution.ResolvedVersion);

    private static Version VersionKey(string version) => AppInfo.Parse(version) ?? new Version();
}

/// <summary>A global admin's note that an error is fixed, stored in <c>errorGroups/{fingerprint}</c>.</summary>
public sealed record ErrorResolution(DateTimeOffset ResolvedAt, string ResolvedVersion);
