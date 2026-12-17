using System.Security.Cryptography;
using NpgsqlTypes;
using Comercio.Api.Data;
using Comercio.Api.Exceptions;
using Comercio.Api.Models;
using Npgsql;

namespace Comercio.Api.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly Database _database;

    public ProductRepository(Database database)
    {
        _database = database;
    }

    // --------------------------------------------------------
    // Obtener todos los productos activos
    // --------------------------------------------------------

    public async Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT
        id,
        category_id,
        code,
        barcode,
        name,
        description,
        unit,
        purchase_price,
        sale_price,
        stock,
        min_stock,
        active,
        vat_rate,
        vat_category
        FROM products
        WHERE active = TRUE
        ORDER BY name;
        """;

        var products = new List<Product>();

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        await using var reader =
        await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            products.Add(MapProduct(reader));
        }

        return products;
    }

    // --------------------------------------------------------
    // Obtener un producto activo por su ID
    // --------------------------------------------------------

    public async Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT
        id,
        category_id,
        code,
        barcode,
        name,
        description,
        unit,
        purchase_price,
        sale_price,
        stock,
        min_stock,
        active,
        vat_rate,
        vat_category
        FROM products
        WHERE id = @id
        AND active = TRUE;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        await using var reader =
        await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return MapProduct(reader);
    }

    // --------------------------------------------------------
    // Crear un producto
    // --------------------------------------------------------

    public async Task<Product> CreateAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        INSERT INTO products (
            category_id,
            code,
            barcode,
            name,
            description,
            unit,
            purchase_price,
            sale_price,
            min_stock,
            vat_rate,
            vat_category
        )
        VALUES (
            @category_id,
            @code,
            @barcode,
            @name,
            @description,
            @unit,
            @purchase_price,
            @sale_price,
            @min_stock,
            @vat_rate,
            @vat_category
        )
        RETURNING id;
        """;

        long id;

        await using (var connection =
        await _database.OpenConnectionAsync(cancellationToken))
        await using (var command =
        new NpgsqlCommand(sql, connection))
        {
            AddProductParameters(command, product);

            try
            {
                var result = await command.ExecuteScalarAsync(
                    cancellationToken
                );

                id = Convert.ToInt64(result);
            }
            catch (PostgresException ex)
            {
                TranslateWriteException(ex, product.CategoryId);
                throw;
            }
        }

        var createdProduct = await GetByIdAsync(
            id,
            cancellationToken
        );

        return createdProduct
        ?? throw new InvalidOperationException(
            "No se pudo recuperar el producto recién creado."
        );
    }

    // --------------------------------------------------------
    // Modificar un producto activo
    // --------------------------------------------------------

    public async Task<bool> UpdateAsync(
        long id,
        Product product,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        UPDATE products
        SET
        category_id = @category_id,
        code = @code,
        barcode = @barcode,
        name = @name,
        description = @description,
        unit = @unit,
        purchase_price = @purchase_price,
        sale_price = @sale_price,
        min_stock = @min_stock,
        vat_rate = @vat_rate,
        vat_category = @vat_category
        WHERE id = @id
        AND active = TRUE;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        AddProductParameters(command, product);

        command.Parameters.AddWithValue("id", id);

        try
        {
            var affectedRows = await command.ExecuteNonQueryAsync(
                cancellationToken
            );

            return affectedRows > 0;
        }
        catch (PostgresException ex)
        {
            TranslateWriteException(ex, product.CategoryId);
            throw;
        }
    }

    // --------------------------------------------------------
    // Baja lógica de un producto
    // --------------------------------------------------------

    public async Task<bool> DeactivateAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        UPDATE products
        SET active = FALSE
        WHERE id = @id
        AND active = TRUE;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        var affectedRows = await command.ExecuteNonQueryAsync(
            cancellationToken
        );

        return affectedRows > 0;
    }

    // --------------------------------------------------------
    // Comprobar existencia de una categoría
    // --------------------------------------------------------

    public async Task<bool> CategoryExistsAsync(
        long categoryId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT EXISTS (
            SELECT 1
            FROM categories
            WHERE id = @id
            AND active = TRUE
        );
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", categoryId);

        var result = await command.ExecuteScalarAsync(
            cancellationToken
        );

        return result is true;
    }

    // --------------------------------------------------------
    // Parámetros comunes para insertar y modificar
    // --------------------------------------------------------

    private static void AddProductParameters(
        NpgsqlCommand command,
        Product product)
    {
        command.Parameters.AddWithValue(
            "category_id",
            (object?)product.CategoryId ?? DBNull.Value
        );

        command.Parameters.AddWithValue(
            "code",
            product.Code
        );

        command.Parameters.AddWithValue(
            "barcode",
            (object?)product.Barcode ?? DBNull.Value
        );

        command.Parameters.AddWithValue(
            "name",
            product.Name
        );

        command.Parameters.AddWithValue(
            "description",
            (object?)product.Description ?? DBNull.Value
        );

        command.Parameters.AddWithValue(
            "unit",
            product.Unit
        );

        command.Parameters.AddWithValue(
            "purchase_price",
            product.PurchasePrice
        );

        command.Parameters.AddWithValue(
            "sale_price",
            product.SalePrice
        );

        command.Parameters.AddWithValue(
            "min_stock",
            product.MinStock
        );

        command.Parameters.AddWithValue(
            "vat_rate",
            product.VatRate
        );

        command.Parameters.AddWithValue(
            "vat_category",
            product.VatCategory
        );
    }

    // --------------------------------------------------------
    // Traducir errores de restricciones PostgreSQL
    // --------------------------------------------------------

    private static void TranslateWriteException(
        PostgresException ex,
        long? categoryId)
    {
        if (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            switch (ex.ConstraintName)
            {
                case "products_code_key":
                    throw new ProductConflictException(
                        "Ya existe un producto con ese código."
                    );

                case "products_barcode_key":
                    throw new ProductConflictException(
                        "Ya existe un producto con ese código de barras."
                    );
            }
        }

        if (
            ex.SqlState == PostgresErrorCodes.ForeignKeyViolation &&
            ex.ConstraintName == "products_category_id_fkey"
        )
        {
            throw new ProductCategoryNotFoundException(
                categoryId ?? 0
            );
        }
    }

    // --------------------------------------------------------
    // Convertir NpgsqlDataReader en Product
    // --------------------------------------------------------

    private static Product MapProduct(NpgsqlDataReader reader)
    {
        return new Product
        {
            Id = reader.GetInt64(0),

            CategoryId = reader.IsDBNull(1)
            ? null
            : reader.GetInt64(1),

            Code = reader.GetString(2),

            Barcode = reader.IsDBNull(3)
            ? null
            : reader.GetString(3),

            Name = reader.GetString(4),

            Description = reader.IsDBNull(5)
            ? null
            : reader.GetString(5),

            Unit = reader.GetString(6),

            PurchasePrice = reader.GetDecimal(7),

            SalePrice = reader.GetDecimal(8),

            Stock = reader.GetDecimal(9),

            MinStock = reader.GetDecimal(10),

            Active = reader.GetBoolean(11),

            VatRate = reader.GetDecimal(12),

            VatCategory = reader.GetString(13)
        };
    }

    public async Task<(IReadOnlyList<Product> Items, long TotalItems)> SearchAsync(
        string? search,
        long? categoryId,
        int pageSize,
        long offset,
        string? sortBy,
        string sortDirection,
        CancellationToken cancellationToken = default)
    {
        const string countSql = """
        SELECT COUNT(*)
        FROM products
        WHERE active = TRUE
        AND (
            @search IS NULL
            OR code ILIKE @pattern
            OR COALESCE(barcode, '') ILIKE @pattern
            OR name ILIKE @pattern
        )
        AND (
            @categoryId IS NULL
            OR category_id = @categoryId
        )
        ;
        """;

        string orderBy = GetOrderBy(sortBy, sortDirection);
        string selectSql = $"""
        SELECT
        id,
        category_id,
        code,
        barcode,
        name,
        description,
        unit,
        purchase_price,
        sale_price,
        stock,
        min_stock,
        active,
        vat_rate,
        vat_category
        FROM products
        WHERE active = TRUE
        AND (
            @search IS NULL
            OR code ILIKE @pattern
            OR COALESCE(barcode, '') ILIKE @pattern
            OR name ILIKE @pattern
        )
        AND (
            @categoryId IS NULL
            OR category_id = @categoryId
        )
        ORDER BY {orderBy}
        LIMIT @pageSize
        OFFSET @offset;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        // Obtener la cantidad total de coincidencias.

        await using var countCommand =
        new NpgsqlCommand(countSql, connection);

        AddSearchParameters(
            countCommand,
            search,
            categoryId);

        var countResult =
        await countCommand.ExecuteScalarAsync(cancellationToken);

        long totalItems = Convert.ToInt64(countResult);

        // Obtener los productos correspondientes a la página.

        await using var selectCommand =
        new NpgsqlCommand(selectSql, connection);

        AddSearchParameters(
            selectCommand,
            search,
            categoryId);

        selectCommand.Parameters.AddWithValue(
            "pageSize",
            NpgsqlDbType.Integer,
            pageSize);

        selectCommand.Parameters.AddWithValue(
            "offset",
            NpgsqlDbType.Bigint,
            offset);

        var products = new List<Product>();

        await using var reader =
        await selectCommand.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            products.Add(MapProduct(reader));
        }

        return (products, totalItems);
    }

    private static void AddSearchParameters(
        NpgsqlCommand command,
        string? search,
        long? categoryId)
    {
        command.Parameters.Add(
            "search",
            NpgsqlDbType.Text
        ).Value = (object?)search ?? DBNull.Value;

        command.Parameters.Add(
            "pattern",
            NpgsqlDbType.Text
        ).Value = search is null
        ? DBNull.Value
        : $"%{search}%";

        command.Parameters.Add(
            "categoryId",
            NpgsqlDbType.Bigint
        ).Value = (object?)categoryId ?? DBNull.Value;
    }

    private static string GetOrderBy(
        string? sortBy,
        string sortDirection)
    {
        if (sortDirection == "none")
            return "name ASC, id ASC";

        string column = sortBy switch
        {
            "code"      => "code",
            "name"      => "name",
            "barcode"   => "barcode",
            "salePrice" => "sale_price",
            "stock"     => "stock",

            _ => throw new ArgumentException(
                "Columna de ordenamiento no válida.")
        };

        string direction = sortDirection switch
        {
            "asc"  => "ASC",
            "desc" => "DESC",

            _ => throw new ArgumentException(
                "Dirección de ordenamiento no válida.")
        };

        return $"{column} {direction}, id ASC";
    }

    private static string GenerateProductCode()
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        var code = new char[6];

        for (int i = 0; i < 3; i++)
        {
            code[i] = letters[
                RandomNumberGenerator.GetInt32(letters.Length)
            ];
        }

        int number = RandomNumberGenerator.GetInt32(1000);

        code[3] = (char)('0' + number / 100);
        code[4] = (char)('0' + number / 10 % 10);
        code[5] = (char)('0' + number % 10);

        return new string(code);
    }

    // --------------------------------------------------------
    // Obtener un producto activo por su código de barras
    // --------------------------------------------------------

    public async Task<Product?> GetByBarcodeAsync(
        string barcode,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT
        id,
        category_id,
        code,
        barcode,
        name,
        description,
        unit,
        purchase_price,
        sale_price,
        stock,
        min_stock,
        active,
        vat_rate,
        vat_category
        FROM products
        WHERE barcode = @barcode
        AND active = TRUE;
        """;

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
        new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "barcode",
            barcode
        );

        await using var reader =
        await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return MapProduct(reader);
    }
}
