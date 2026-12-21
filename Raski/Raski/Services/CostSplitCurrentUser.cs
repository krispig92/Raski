using CostSplit.Groups.Services;
using CostSplitProfile = CostSplit.Groups.Models.UserProfile;

namespace Raski.Services;

/// <summary>Gives the CostSplit package (B-057) Raski's signed-in user; the package never signs anyone in itself.</summary>
public sealed class CostSplitCurrentUser : ICurrentUser, IDisposable
{
    private readonly IAuthService _authService;

    public CostSplitCurrentUser(IAuthService authService)
    {
        _authService = authService;
        _authService.StateChanged += OnStateChanged;
    }

    public CostSplitProfile? Current => _authService.Current is { } user
        ? new CostSplitProfile
        {
            Uid = user.Uid,
            DisplayName = user.DisplayName,
            Email = user.Email,
            PhotoUrl = string.IsNullOrEmpty(user.PhotoUrl) ? null : user.PhotoUrl
        }
        : null;

    public event Action? Changed;

    private void OnStateChanged() => Changed?.Invoke();

    public void Dispose() => _authService.StateChanged -= OnStateChanged;
}
