using Krona.Groups.Services;
using LifeHub.Identity.Services;

namespace Raski.Services;

public sealed class SwishNumberService(IProfileService profiles, IAuthService authService) : ISwishNumberService
{
    // The limit in LifeHub's rules for profiles/{uid}.
    private const int MaxLength = 20;

    public async Task<string?> GetMineAsync(CancellationToken ct = default)
    {
        var profile = await profiles.GetAsync(CurrentUser.Uid, ct);
        return string.IsNullOrWhiteSpace(profile?.SwishNumber) ? null : profile.SwishNumber;
    }

    public async Task SaveMineAsync(string? number, CancellationToken ct = default)
    {
        var user = CurrentUser;
        var value = string.IsNullOrWhiteSpace(number) ? null : number.Trim();

        try
        {
            await profiles.SaveSwishNumberAsync(user.Uid, value, ct);
        }
        catch (InvalidOperationException)
        {
            // The profile is created in the background at sign-in and may not be there yet. The name is public,
            // so the e-mail that the name falls back to is never sent.
            var name = user.DisplayName == user.Email ? "" : user.DisplayName;
            await profiles.EnsureAsync(user.Uid, name, user.Email, ct);
            await profiles.SaveSwishNumberAsync(user.Uid, value, ct);
        }
    }

    public bool IsValid(string? number) =>
        number?.Trim().Length <= MaxLength && SwishLink.NormalizeNumber(number) is not null;

    public bool IsSame(string? first, string? second) =>
        (first ?? "").Trim() == (second ?? "").Trim()
        || (SwishLink.NormalizeNumber(first) is { } normalized && normalized == SwishLink.NormalizeNumber(second));

    private Models.UserProfile CurrentUser =>
        authService.Current ?? throw new InvalidOperationException("Ingen inloggad användare.");
}
