using Npgsql;

namespace Comercio.Api.Data;

public sealed class Database
{
    private readonly NpgsqlDataSource _dataSource;

    public Database(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public ValueTask<NpgsqlConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        return _dataSource.OpenConnectionAsync(cancellationToken);
    }
}
