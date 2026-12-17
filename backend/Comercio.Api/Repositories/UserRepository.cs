using System.Security.Cryptography;
using System.Text;
using Comercio.Api.Data;
using Comercio.Api.Interfaces;
using Comercio.Api.Models;
using Npgsql;

namespace Comercio.Api.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly Database _database;

    public UserRepository(Database database)
    {
        _database = database;
    }

    public async Task<UserCredentials?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT
        id,
        username,
        password_hash,
        full_name,
        active
        FROM users
        WHERE username = @username;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("username", username);

        await using var reader =
        await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new UserCredentials
        {
            Id = reader.GetInt64(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            FullName = reader.GetString(3),
            Active = reader.GetBoolean(4)
        };
    }

    public async Task UpdatePasswordHashAsync(
        long userId,
        string passwordHash,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        UPDATE users
        SET password_hash = @password_hash
        WHERE id = @id;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", userId);
        command.Parameters.AddWithValue("password_hash", passwordHash);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task CreateSessionAsync(
        long userId,
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        INSERT INTO user_sessions (
            user_id,
            token_hash
        )
        VALUES (
            @user_id,
            @token_hash
        );
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("user_id", userId);
        command.Parameters.AddWithValue("token_hash", tokenHash);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<AuthenticatedUser?> GetSessionUserAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT
        u.id,
        u.username,
        u.full_name
        FROM user_sessions s
        INNER JOIN users u ON u.id = s.user_id
        WHERE s.token_hash = @token_hash
        AND s.revoked_at IS NULL
        AND u.active = TRUE;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("token_hash", tokenHash);

        await using var reader =
        await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        var user = new AuthenticatedUser
        {
            Id = reader.GetInt64(0),
            Username = reader.GetString(1),
            FullName = reader.GetString(2)
        };

        await reader.CloseAsync();

        const string updateSql = """
        UPDATE user_sessions
        SET last_seen_at = CURRENT_TIMESTAMP
        WHERE token_hash = @token_hash
        AND revoked_at IS NULL;
        """;

        await using var updateCommand =
        new NpgsqlCommand(updateSql, connection);

        updateCommand.Parameters.AddWithValue(
            "token_hash",
            tokenHash
        );

        await updateCommand.ExecuteNonQueryAsync(cancellationToken);

        return user;
    }

    public async Task RevokeSessionAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        UPDATE user_sessions
        SET revoked_at = CURRENT_TIMESTAMP
        WHERE token_hash = @token_hash
        AND revoked_at IS NULL;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("token_hash", tokenHash);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
