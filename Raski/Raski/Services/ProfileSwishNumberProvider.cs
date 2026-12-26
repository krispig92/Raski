using Krona.Groups.Services;
using LifeHub.Identity.Services;

namespace Raski.Services;

/// <summary>
/// Gives the Krona package (B-057) the participants' Swish numbers from their shared profiles, for the button that
/// pays with Swish. Users without a valid number are left out.
/// </summary>
public sealed class ProfileSwishNumberProvider(IProfileService profiles) : ISwishNumberProvider
{
    public async Task<IReadOnlyDictionary<string, string>> GetForUsersAsync(
        IReadOnlyCollection<string> uids, CancellationToken ct = default)
    {
        var numbers = new Dictionary<string, string>();

        foreach (var (uid, profile) in await profiles.GetManyAsync(uids, ct))
        {
            if (SwishLink.NormalizeNumber(profile.SwishNumber) is { } number)
            {
                numbers[uid] = number;
            }
        }

        return numbers;
    }
}
