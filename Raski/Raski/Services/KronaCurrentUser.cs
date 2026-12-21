using Krona.Groups.Services;
using KronaProfile = Krona.Groups.Models.UserProfile;

namespace Raski.Services;

/// <summary>Gives the Krona package (B-057) Raski's signed-in user; the package never signs anyone in itself.</summary>
public sealed class KronaCurrentUser : ICurrentUser, IDisposable
{
    private readonly IAuthService _authService;

    public KronaCurrentUser(IAuthService authService)
    {
        _authService = authService;
        _authService.StateChanged += OnStateChanged;
    }

    public KronaProfile? Current => _authService.Current is { } user
        ? new KronaProfile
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
