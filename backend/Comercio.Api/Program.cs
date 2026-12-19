using Comercio.Api.Data;
using Comercio.Api.Repositories;
using Comercio.Api.Services;
using Npgsql;
using Comercio.Api.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------
// Servicios ASP.NET Core
// ------------------------------------------------------------

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ------------------------------------------------------------
// Conexión PostgreSQL mediante Npgsql
// ------------------------------------------------------------

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException
    (
        "No se configuró la cadena de conexión DefaultConnection."
    );
}

// NpgsqlDataSource administra el pool de conexiones.
// Se crea una sola instancia para toda la aplicación.

builder.Services.AddSingleton<NpgsqlDataSource>
(
    _ => NpgsqlDataSource.Create(connectionString)
);

// ------------------------------------------------------------
// Acceso a datos, repositorios y servicios
// ------------------------------------------------------------

builder.Services.AddSingleton<Database>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IArcaConfigurationRepository, ArcaConfigurationRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICashSessionRepository, CashSessionRepository>();
builder.Services.AddScoped<ICashSessionService, CashSessionService>();

// ------------------------------------------------------------
// Construcción de la aplicación
// ------------------------------------------------------------

var app = builder.Build();

// ------------------------------------------------------------
// Configuración HTTP
// ------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Ver explicación en https://www.luislopez.com.ar/comercioLu2/documentos/desarrollo/useHttpsRedirection.html
// app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

// ------------------------------------------------------------
// Comprobación de conexión con PostgreSQL
// ------------------------------------------------------------

app.MapGet
(
    "/api/health/database",
    async (
        NpgsqlDataSource dataSource,
        ILogger<Program> logger,
        CancellationToken cancellationToken
    ) =>
    {
        try
        {
            await using var command = dataSource.CreateCommand("SELECT current_database()");

            var databaseName = (string?)await command.ExecuteScalarAsync(cancellationToken);

            return Results.Ok
            (
                new
                {
                    status = "ok",
                    database = databaseName
                }
            );
        }
        catch (NpgsqlException ex)
        {
            logger.LogError
            (
                ex,
                "Error al conectarse con PostgreSQL."
            );

            return Results.Problem
            (
                title: "No se pudo conectar con PostgreSQL.",
                statusCode: StatusCodes.Status503ServiceUnavailable
            );
        }
    }
);

// ------------------------------------------------------------
// Inicio
// ------------------------------------------------------------

app.Run();
