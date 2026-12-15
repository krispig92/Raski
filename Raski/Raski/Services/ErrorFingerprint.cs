using System.Globalization;
using System.Text.RegularExpressions;
using Raski.Models;

namespace Raski.Services;

/// <summary>
/// Groups occurrences of the same error. Everything that varies between occurrences of one bug
/// (ids, numbers, line positions, hashed file names, hosts) is normalized away before hashing.
/// </summary>
internal static partial class ErrorFingerprint
{
    public static string Compute(ErrorSource source, string type, string message, string location)
    {
        var key = string.Join('|', source, type, NormalizeMessage(message), NormalizeLocation(location));
        return Fnv1a64(key).ToString("x16", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// One outage gives the same group whatever file failed and however the browser words it. A
    /// JavaScript failure is the app failing to start or load, so where it happened does not matter.
    /// </summary>
    public static string ComputeNetwork(ErrorSource source, string location)
    {
        var place = source == ErrorSource.JavaScript ? "" : NormalizeLocation(location);
        return Fnv1a64(string.Join('|', "network", source, place)).ToString("x16", CultureInfo.InvariantCulture);
    }

    /// <summary>A request that failed before it reached the server, in any of the browsers' wordings.</summary>
    public static bool IsNetworkFailure(string message) => NetworkFailurePattern().IsMatch(message);

    /// <summary>The first frame from Raski's own code, or else the first frame at all.</summary>
    public static string TopFrame(string stack)
    {
        var frames = stack
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Where(IsFrame)
            .ToList();

        return frames.FirstOrDefault(f => f.Contains("Raski.", StringComparison.Ordinal))
            ?? frames.FirstOrDefault()
            ?? "";
    }

    /// <summary>Removes e-mail addresses so that no personal data beyond the uid is stored.</summary>
    public static string Scrub(string text) => EmailPattern().Replace(text, "<e-post>");

    private static bool IsFrame(string line) =>
        line.StartsWith("at ", StringComparison.Ordinal) // .NET and Chromium
        || line.Contains("@http", StringComparison.Ordinal); // Safari and Firefox: "name@https://host/file.js:1:2"

    private static string NormalizeMessage(string message)
    {
        // Firebase errors carry the JS stack in the message after the first line.
        var firstLine = message.Split('\n', 2)[0].Trim();
        var normalized = EmailPattern().Replace(firstLine, "<e-post>");
        normalized = IdPattern().Replace(normalized, "<id>");
        return NumberPattern().Replace(normalized, "<n>");
    }

    private static string NormalizeLocation(string location)
    {
        var normalized = DotNetSourcePattern().Replace(location, "");
        normalized = HostPattern().Replace(normalized, "");
        normalized = HashedFilePattern().Replace(normalized, "$1");
        normalized = LinePositionPattern().Replace(normalized, "");
        return NumberPattern().Replace(normalized, "<n>");
    }

    private static ulong Fnv1a64(string text)
    {
        var hash = 14695981039346656037UL;

        foreach (var c in text)
        {
            hash ^= c;
            hash *= 1099511628211UL;
        }

        return hash;
    }

    // Chromium: "Failed to fetch", also for dynamic imports. Firefox: "NetworkError when attempting
    // to fetch resource", "error loading dynamically imported module". Safari: "Load failed",
    // "Importing a module script failed". Blazor: "download '…' failed 0" (status 0 = no response).
    // Firebase Auth: "auth/network-request-failed".
    [GeneratedRegex(
        @"Failed to fetch|NetworkError when attempting to fetch|error loading dynamically imported module|\bLoad failed\b|Importing a module script failed|download '[^']*' failed 0\b|auth/network-request-failed",
        RegexOptions.IgnoreCase)]
    private static partial Regex NetworkFailurePattern();

    [GeneratedRegex(@"[\w.+-]+@[\w-]+(\.[\w-]+)+")]
    private static partial Regex EmailPattern();

    // Firestore auto ids, GUIDs and similar.
    [GeneratedRegex(@"\b(?=[A-Za-z0-9-]*\d)[A-Za-z0-9-]{16,}\b")]
    private static partial Regex IdPattern();

    [GeneratedRegex(@"\d+")]
    private static partial Regex NumberPattern();

    // " in /path/File.razor:line 12" in .NET frames.
    [GeneratedRegex(@"\s+in\s+.*$")]
    private static partial Regex DotNetSourcePattern();

    [GeneratedRegex(@"https?://[^/\s)]+")]
    private static partial Regex HostPattern();

    // blazor.webassembly.abc123def.js -> blazor.webassembly.js
    [GeneratedRegex(@"\.[a-z0-9]{8,}(\.m?js)")]
    private static partial Regex HashedFilePattern();

    [GeneratedRegex(@":\d+(:\d+)?")]
    private static partial Regex LinePositionPattern();
}
