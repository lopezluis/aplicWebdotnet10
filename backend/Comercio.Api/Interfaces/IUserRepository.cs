using Comercio.Api.Models;

namespace Comercio.Api.Interfaces;

public interface IUserRepository
{
    Task<UserCredentials?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default
    );

    Task UpdatePasswordHashAsync(
        long userId,
        string passwordHash,
        CancellationToken cancellationToken = default
    );

    Task CreateSessionAsync(
        long userId,
        string tokenHash,
        CancellationToken cancellationToken = default
    );

    Task<AuthenticatedUser?> GetSessionUserAsync(
        string tokenHash,
        CancellationToken cancellationToken = default
    );

    Task RevokeSessionAsync(
        string tokenHash,
        CancellationToken cancellationToken = default
    );
}

public sealed class UserCredentials
{
    public long Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public bool Active { get; set; }
}
