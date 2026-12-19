using Comercio.Api.Data;
using Comercio.Api.Interfaces;
using Comercio.Api.Models;
using Npgsql;
using NpgsqlTypes;

namespace Comercio.Api.Repositories;

public sealed class ArcaConfigurationRepository : IArcaConfigurationRepository
{
    private readonly Database _database;

    public ArcaConfigurationRepository(Database database)
    {
        _database = database;
    }

    public async Task<ArcaConfiguration?> GetActiveByInvoiceTypeAsync(
        short invoiceType,
        CancellationToken cancellationToken = default)
    {
        if (invoiceType <= 0)
        {
            throw new ArgumentException(
                "El tipo de comprobante no es válido.",
                nameof(invoiceType)
            );
        }

        const string sql = """
        SELECT
        id,
        environment,
        cuit,
        point_of_sale,
        invoice_type,
        active
        FROM arca_configuration
        WHERE active = TRUE
        AND invoice_type = @invoiceType
        ORDER BY id
        LIMIT 2;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.Add(
            "invoiceType",
            NpgsqlDbType.Smallint
        ).Value = invoiceType;

        await using var reader =
        await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        var configuration = new ArcaConfiguration
        {
            Id = reader.GetInt64(0),
            Environment = reader.GetString(1),
            Cuit = reader.GetString(2),
            PointOfSale = reader.GetInt16(3),
            InvoiceType = reader.GetInt16(4),
            Active = reader.GetBoolean(5)
        };

        if (await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException(
                $"Existe más de una configuración ARCA activa " +
                $"para el tipo de comprobante {invoiceType}."
            );
        }

        return configuration;
    }
}
