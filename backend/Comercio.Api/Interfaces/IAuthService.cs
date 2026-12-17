using Comercio.Api.Models;

namespace Comercio.Api.Interfaces;

public interface IAuthService
{
    Task<(AuthenticatedUser User, string Token)?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default
    );

    Task<AuthenticatedUser?> GetSessionUserAsync(
        string token,
        CancellationToken cancellationToken = default
    );

    Task LogoutAsync(
        string token,
        CancellationToken cancellationToken = default
    );
}
