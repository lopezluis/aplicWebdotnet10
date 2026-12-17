using System.Security.Cryptography;
using System.Text;
using Comercio.Api.Interfaces;
using Comercio.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace Comercio.Api.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _repository;

    private readonly PasswordHasher<AuthenticatedUser> _hasher;

    public AuthService(IUserRepository repository)
    {
        _repository = repository;
        _hasher = new PasswordHasher<AuthenticatedUser>();
    }

    public async Task<(AuthenticatedUser User, string Token)?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        string username = request.Username.Trim();

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return null;
        }

        var credentials = await _repository.GetByUsernameAsync(
            username,
            cancellationToken
        );

        if (credentials is null || !credentials.Active)
            return null;

        var user = new AuthenticatedUser
        {
            Id = credentials.Id,
            Username = credentials.Username,
            FullName = credentials.FullName
        };

        var verification = _hasher.VerifyHashedPassword(
            user,
            credentials.PasswordHash,
            request.Password
        );

        if (verification == PasswordVerificationResult.Failed)
            return null;

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            string newHash = _hasher.HashPassword(
                user,
                request.Password
            );

            await _repository.UpdatePasswordHashAsync(
                user.Id,
                newHash,
                cancellationToken
            );
        }

        byte[] randomBytes = RandomNumberGenerator.GetBytes(32);

        string token = Convert.ToBase64String(randomBytes)
        .Replace("+", "-")
        .Replace("/", "_")
        .TrimEnd('=');

        string tokenHash = HashToken(token);

        await _repository.CreateSessionAsync(
            user.Id,
            tokenHash,
            cancellationToken
        );

        return (user, token);
    }

    public Task<AuthenticatedUser?> GetSessionUserAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Task.FromResult<AuthenticatedUser?>(null);

        return _repository.GetSessionUserAsync(
            HashToken(token),
                                               cancellationToken
        );
    }

    public Task LogoutAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Task.CompletedTask;

        return _repository.RevokeSessionAsync(
            HashToken(token),
                                              cancellationToken
        );
    }

    private static string HashToken(string token)
    {
        byte[] hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(token)
        );

        return Convert.ToHexString(hash);
    }
}
