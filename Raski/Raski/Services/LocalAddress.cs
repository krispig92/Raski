namespace Raski.Services;

/// <summary>Return addresses taken from the query string ("fran").</summary>
public static class LocalAddress
{
    /// <summary>The address when it is relative and within the app, so a link can't send the user to another site.</summary>
    public static string? OrNull(string? address) =>
        address is { Length: > 0 } && address[0] is not ('/' or '\\') && !address.Contains(':') ? address : null;
}
