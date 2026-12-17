using Comercio.Api.Data;
using Comercio.Api.Interfaces;
using Comercio.Api.Models;
using Npgsql;

namespace Comercio.Api.Repositories;

public sealed class CashSessionRepository : ICashSessionRepository
{
    private readonly Database _database;

    public CashSessionRepository(Database database)
    {
        _database = database;
    }

    // --------------------------------------------------------
    // Obtener la sesión abierta de la caja activa
    // --------------------------------------------------------

    public async Task<CashSession?> GetCurrentAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        long registerId = await GetActiveCashRegisterIdAsync(
            connection,
            null,
            cancellationToken
        );

        const string sql = """
        SELECT
        cs.id,
        cs.cash_register_id,
        cr.name,
        cs.opened_by,
        opener.full_name,
        cs.closed_by,
        closer.full_name,
        cs.opened_at,
        cs.closed_at,
        cs.opening_amount,
        cs.closing_amount,
        cs.status
        FROM cash_sessions cs
        INNER JOIN cash_register cr
        ON cr.id = cs.cash_register_id
        INNER JOIN users opener
        ON opener.id = cs.opened_by
        LEFT JOIN users closer
        ON closer.id = cs.closed_by
        WHERE cs.cash_register_id = @register_id
        AND cs.status = 'OPEN';
        """;

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("register_id", registerId);

        await using var reader =
        await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return MapSession(reader);
    }

    // --------------------------------------------------------
    // Abrir una sesión de caja
    // --------------------------------------------------------

    public async Task<CashSession> OpenAsync(
        long userId,
        decimal openingAmount,
        CancellationToken cancellationToken = default)
    {
        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var transaction =
        await connection.BeginTransactionAsync(cancellationToken);

        long registerId = await GetActiveCashRegisterIdAsync(
            connection,
            transaction,
            cancellationToken
        );

        const string checkSql = """
        SELECT EXISTS (
            SELECT 1
            FROM cash_sessions
            WHERE cash_register_id = @register_id
            AND status = 'OPEN'
        );
        """;

        await using (var checkCommand =
        new NpgsqlCommand(checkSql, connection, transaction))
        {
            checkCommand.Parameters.AddWithValue(
                "register_id",
                registerId
            );

            bool alreadyOpen = (bool)(
                await checkCommand.ExecuteScalarAsync(cancellationToken)
                ?? false
            );

            if (alreadyOpen)
            {
                throw new InvalidOperationException(
                    "La caja ya tiene una sesión abierta."
                );
            }
        }

        const string insertSql = """
        INSERT INTO cash_sessions (
            cash_register_id,
            opened_by,
            opening_amount,
            status
        )
        VALUES (
            @register_id,
            @user_id,
            @opening_amount,
            'OPEN'
        )
        RETURNING id;
        """;

        long sessionId;

        try
        {
            await using var command =
            new NpgsqlCommand(insertSql, connection, transaction);

            command.Parameters.AddWithValue("register_id", registerId);
            command.Parameters.AddWithValue("user_id", userId);
            command.Parameters.AddWithValue(
                "opening_amount",
                openingAmount
            );

            sessionId = Convert.ToInt64(
                await command.ExecuteScalarAsync(cancellationToken)
            );
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            throw new InvalidOperationException(
                "La caja ya tiene una sesión abierta.",
                ex
            );
        }

        await transaction.CommitAsync(cancellationToken);

        return await GetSessionByIdAsync(
            sessionId,
            cancellationToken
        );
    }

    // --------------------------------------------------------
    // Cerrar una sesión de caja
    // --------------------------------------------------------

    public async Task<CashSession> CloseAsync(
        long userId,
        decimal closingAmount,
        CancellationToken cancellationToken = default)
    {
        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var transaction =
        await connection.BeginTransactionAsync(cancellationToken);

        long registerId = await GetActiveCashRegisterIdAsync(
            connection,
            transaction,
            cancellationToken
        );

        const string selectSql = """
        SELECT
        cs.id,
        cs.cash_register_id,
        cr.name,
        cs.opened_by,
        opener.full_name,
        cs.closed_by,
        closer.full_name,
        cs.opened_at,
        cs.closed_at,
        cs.opening_amount,
        cs.closing_amount,
        cs.status
        FROM cash_sessions cs
        INNER JOIN cash_register cr
        ON cr.id = cs.cash_register_id
        INNER JOIN users opener
        ON opener.id = cs.opened_by
        LEFT JOIN users closer
        ON closer.id = cs.closed_by
        WHERE cs.cash_register_id = @register_id
        AND cs.status = 'OPEN'
        FOR UPDATE OF cs;
        """;

        CashSession? session;

        await using (var command =
        new NpgsqlCommand(selectSql, connection, transaction))
        {
            command.Parameters.AddWithValue("register_id", registerId);

            await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

            session = await reader.ReadAsync(cancellationToken)
            ? MapSession(reader)
            : null;
        }

        if (session is null)
        {
            throw new InvalidOperationException(
                "No existe una sesión de caja abierta para cerrar."
            );
        }

        const string updateSql = """
        UPDATE cash_sessions
        SET
        status = 'CLOSED',
        closed_by = @user_id,
        closed_at = CURRENT_TIMESTAMP,
        closing_amount = @closing_amount
        WHERE id = @session_id;
        """;

        await using (var command =
        new NpgsqlCommand(updateSql, connection, transaction))
        {
            command.Parameters.AddWithValue("user_id", userId);
            command.Parameters.AddWithValue(
                "closing_amount",
                closingAmount
            );
            command.Parameters.AddWithValue("session_id", session.Id);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return await GetSessionByIdAsync(
            session.Id,
            cancellationToken
        );
    }

    // --------------------------------------------------------
    // Obtener el identificador de la única caja activa
    // --------------------------------------------------------

    private static async Task<long> GetActiveCashRegisterIdAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        CancellationToken cancellationToken)
    {
        const string sql = """
        SELECT id
        FROM cash_register
        WHERE active = TRUE
        ORDER BY id
        FOR UPDATE;
        """;

        const string unlockedSql = """
        SELECT id
        FROM cash_register
        WHERE active = TRUE
        ORDER BY id;
        """;

        await using var command = new NpgsqlCommand(
            transaction is null ? unlockedSql : sql,
            connection,
            transaction
        );

        var ids = new List<long>();

        await using var reader =
        await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            ids.Add(reader.GetInt64(0));
        }

        if (ids.Count != 1)
        {
            throw new InvalidOperationException(
                "Debe existir exactamente una caja activa."
            );
        }

        return ids[0];
    }

    // --------------------------------------------------------
    // Obtener una sesión por su identificador
    // --------------------------------------------------------

    private async Task<CashSession> GetSessionByIdAsync(
        long sessionId,
        CancellationToken cancellationToken)
    {
        const string sql = """
        SELECT
        cs.id,
        cs.cash_register_id,
        cr.name,
        cs.opened_by,
        opener.full_name,
        cs.closed_by,
        closer.full_name,
        cs.opened_at,
        cs.closed_at,
        cs.opening_amount,
        cs.closing_amount,
        cs.status
        FROM cash_sessions cs
        INNER JOIN cash_register cr
        ON cr.id = cs.cash_register_id
        INNER JOIN users opener
        ON opener.id = cs.opened_by
        LEFT JOIN users closer
        ON closer.id = cs.closed_by
        WHERE cs.id = @session_id;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("session_id", sessionId);

        await using var reader =
        await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException(
                "No se pudo recuperar la sesión de caja."
            );
        }

        return MapSession(reader);
    }

    // --------------------------------------------------------
    // Convertir el resultado SQL en CashSession
    // --------------------------------------------------------

    private static CashSession MapSession(NpgsqlDataReader reader)
    {
        return new CashSession
        {
            Id = reader.GetInt64(0),
            CashRegisterId = reader.GetInt64(1),
            CashRegisterName = reader.GetString(2),
            OpenedBy = reader.GetInt64(3),
            OpenedByName = reader.GetString(4),
            ClosedBy = reader.IsDBNull(5)
            ? null
            : reader.GetInt64(5),
            ClosedByName = reader.IsDBNull(6)
            ? null
            : reader.GetString(6),
            OpenedAt = reader.GetDateTime(7),
            ClosedAt = reader.IsDBNull(8)
            ? null
            : reader.GetDateTime(8),
            OpeningAmount = reader.GetDecimal(9),
            ClosingAmount = reader.IsDBNull(10)
            ? null
            : reader.GetDecimal(10),
            Status = reader.GetString(11)
        };
    }
}
