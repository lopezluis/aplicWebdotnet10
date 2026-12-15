using Comercio.Api.Data;
using Comercio.Api.Models;
using Npgsql;

namespace Comercio.Api.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly Database _database;

    public CategoryRepository(Database database)
    {
        _database = database;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT id, name, description, active
        FROM categories
        WHERE active = TRUE
        ORDER BY name;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        await using var reader =
        await command.ExecuteReaderAsync(cancellationToken);

        var categories = new List<Category>();

        while (await reader.ReadAsync(cancellationToken))
        {
            categories.Add(new Category
            {
                Id = reader.GetInt64(0),
                           Name = reader.GetString(1),
                           Description = reader.IsDBNull(2)
                           ? null
                           : reader.GetString(2),
                           Active = reader.GetBoolean(3)
            });
        }

        return categories;
    }
}
