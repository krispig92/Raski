namespace Raski.Services;

/// <summary>
/// The signed-in user's Swish number, kept in the profile shared with the other LifeHub apps (B-138), so a number
/// entered here also works in Krona and the other way around.
/// </summary>
public interface ISwishNumberService
{
    /// <summary>The number as the user wrote it, or null when there is none.</summary>
    Task<string?> GetMineAsync(CancellationToken ct = default);

    /// <summary>Saves the number, or clears it with null or blank.</summary>
    Task SaveMineAsync(string? number, CancellationToken ct = default);

    /// <summary>Whether Swish can pay to the number: a Swedish mobile number or a 123 number.</summary>
    bool IsValid(string? number);

    /// <summary>Whether two numbers are the same however they are written, e.g. with or without spaces.</summary>
    bool IsSame(string? first, string? second);
}
