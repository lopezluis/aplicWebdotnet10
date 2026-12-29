# Infraestructura del Back End

El objetivo de esta etapa es:

1. Crear una solución .NET 10 llamada Comercio.
2. Crear el proyecto ASP.NET Core Web API.
3. Instalar y configurar Npgsql para conectarnos a PostgreSQL 17.
4. Centralizar la conexión a la base de datos para reutilizarla desde los futuros repositorios.
5. Comprobar que la aplicación puede conectarse correctamente a comercio.

Se utiliza NpgsqlDataSource, que es la forma recomendada de administrar conexiones en las versiones actuales de Npgsql. No se abre una conexión nueva permanentemente ni se guarda una conexión global abierta.

## 1. Comprobar el entorno .NET

En Debian 13.8, ejecutar:

~~~bash
dotnet --version
~~~

Obtenemos la versión 10.0.505.

Comprobar los SDK instalados:

~~~bash
dotnet --list-sdks
~~~

Si ya tenés instalado el SDK .NET 10, no necesitás instalar nada adicional.

## 2. Crear la solución y el proyecto ASP.NET Core

Propongo esta estructura inicial:

~~~text
aplicWebdotnet10/
├── Comercio.sln
└── backend/
    └── Comercio.Api/
        ├── Comercio.Api.csproj
        ├── Program.cs
        ├── appsettings.json
        ├── Controllers/
        ├── Data/
        ├── Models/
        ├── Repositories/
        └── Services/
~~~

Vamos a utilizar controladores (Controllers) en lugar de Minimal APIs para mantener una organización clara a medida que crezca el sistema.

Desde la terminal, ejecutá:

~~~bash
cd /home/llopez/Projects
mkdir aplicWebdotnet10
cd aplicWebdotnet10
# Crear la solución .NET
dotnet new sln -n Comercio --format sln
# Crear el proyecto ASP.NET Core Web API
dotnet new webapi --use-controllers -f net10.0 -n Comercio.Api -o backend/Comercio.Api
# Incorporar el proyecto a la solución
dotnet sln Comercio.sln add backend/Comercio.Api/Comercio.Api.csproj
~~~

La opción --use-controllers es importante: hace que el proyecto utilice controladores en lugar del modelo Minimal API predeterminado de la plantilla actual.

## Instalar Npgsql

Ingresá al directorio del proyecto:

~~~bash
cd backend/Comercio.Api
~~~

Instalá el paquete:

~~~bash
dotnet add package Npgsql
~~~

No necesitamos instalar Entity Framework Core. En este proyecto utilizaremos **Npgsql directamente**, mediante SQL explícito, lo que nos permitirá controlar las consultas y evitar una capa de abstracción innecesaria.

Npgsql implementa ADO.NET y proporciona acceso directo a PostgreSQL.

Comprobá que se haya instalado:

~~~bash
dotnet list package
~~~

Deberías encontrar **Npgsql** entre las dependencias del proyecto.

## 3. Preparar el usuario de PostgreSQL

La aplicación no se conecte utilizando el usuario administrativo postgres.

Se creó un usuario específico, con permisos sobre la base de datos comercio.

Conectate como administrador:

/usr/bin/su postgres --command="/usr/lib/postgresql/17/bin/psql --host=192.168.0.100 --port=5432 --dbname=comercioLu --username=postgres"

Ejecutá:

~~~sql
CREATE ROLE comercio_app LOGIN PASSWORD 'REEMPLAZAR_POR_UNA_CLAVE_SEGURA';
GRANT CONNECT ON DATABASE comercio TO comercio_app;
~~~

Ahora conectate a la base de datos:

<div class="sourceCode" id="cb9"><pre class="sourceCode sql"><code class="sourceCode sql"><span id="cb9-1"><a href="#cb9-1" aria-hidden="true" tabindex="-1"></a>&bsol;c comercio</span></code></pre></div>

Otorgale permisos sobre el esquema y las tablas existentes:

~~~sql
GRANT USAGE ON SCHEMA public TO comercio_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO comercio_app;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO comercio_app;
~~~

Finalmente:

~~~sql
\q
~~~

Importante: estos permisos son para la ejecución normal de la aplicación. El usuario comercio_app no necesita permisos para crear o eliminar tablas. Las modificaciones estructurales de la base de datos las realizaremos mediante un usuario administrativo.

Si ya tenés un usuario de aplicación y permisos configurados, podés conservarlos y omitir este paso.

## 4. Configurar la cadena de conexión

Vamos a utilizar la configuración de ASP.NET Core para evitar que la cadena de conexión quede escrita directamente en el código C#.

Abrí appsettings.json y dejalo así:

~~~text
{
    "ConnectionStrings": {
        "DefaultConnection": ""
    },

    "Logging": {
        "LogLevel": {
            "Default": "Information",
            "Microsoft.AspNetCore": "Warning"
        }
    },

    "AllowedHosts": "*"
}
~~~

La cadena de conexión real la guardaremos mediante User Secrets, que permite mantener las credenciales fuera de los archivos del proyecto.

Desde backend/Comercio.Api, ejecutá:

~~~bash
dotnet user-secrets init
~~~

Responde:

~~~text
Set UserSecretsId to 'b71309a9-2202-4fa3-9dd9-cc95a2093f37' for MSBuild project '/home/llopez/Projects/aplicWebdotnet10/backend/Comercio.Api/Comercio.Api.csproj'.
~~~

Luego configurá la conexión:

~~~bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=192.168.0.100;Port=5432;Database=comercioLu;Username=llopez;Password=<el correspondiente>;Pooling=true"
~~~

Establecer la contraseña que configuraste para PostgreSQL.

Podés comprobar que el secreto fue guardado con:

~~~bash
dotnet user-secrets list
~~~

Responde:

~~~text
ConnectionStrings:DefaultConnection = Host=192.168.0.100;Port=5432;Database=comercioLu;Username=llopez;Password=<el correspondiente>;Pooling=true
~~~

Tené presente que ese comando muestra también el valor de la cadena. No compartas su salida si contiene credenciales.

## 5. Configurar Npgsql en Program.cs

Ahora vamos a configurar la conexión para que ASP.NET Core administre un único **NpgsqlDataSource**.

Creá el archivo Program.cs con este contenido:

~~~cs
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------
// Servicios ASP.NET Core
// ------------------------------------------------------------

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ------------------------------------------------------------
// Conexión PostgreSQL mediante Npgsql
// ------------------------------------------------------------

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se configuró la cadena de conexión DefaultConnection."
    );
}

// NpgsqlDataSource administra el pool de conexiones.
// Se crea una sola instancia para toda la aplicación.

builder.Services.AddSingleton<NpgsqlDataSource>(
    _ => NpgsqlDataSource.Create(connectionString)
);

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

app.UseHttpsRedirection();

app.MapControllers();

// ------------------------------------------------------------
// Comprobación de conexión con PostgreSQL
// ------------------------------------------------------------

app.MapGet(
    "/api/health/database",
    async (
        NpgsqlDataSource dataSource,
        ILogger<Program> logger,
        CancellationToken cancellationToken
    ) =>
    {
        try
        {
            await using var command =
                dataSource.CreateCommand("SELECT current_database()");

            var databaseName =
                (string?)await command.ExecuteScalarAsync(cancellationToken);

            return Results.Ok(new
            {
                status = "ok",
                database = databaseName
            });
        }
        catch (NpgsqlException ex)
        {
            logger.LogError(
                ex,
                "Error al conectarse con PostgreSQL."
            );

            return Results.Problem(
                title = "No se pudo conectar con PostgreSQL.",
                statusCode = StatusCodes.Status503ServiceUnavailable
            );
        }
    }
);

// ------------------------------------------------------------
// Inicio
// ------------------------------------------------------------

app.Run();
~~~

Una aclaración: en el bloque anterior, en la llamada a Results.Problem, la sintaxis correcta de C# para los argumentos nombrados es title: y statusCode:, no =. Por lo tanto, esa parte debe quedar así:

~~~cs
return Results.Problem(
    title: "No se pudo conectar con PostgreSQL.",
    statusCode: StatusCodes.Status503ServiceUnavailable
);
~~~

La decisión de utilizar NpgsqlDataSource es importante: administra el pool de conexiones y es seguro para utilizarse concurrentemente desde los distintos servicios y repositorios. Cada operación solicitará su propia conexión y la liberará cuando termine.

## 6. Limpiar los archivos de ejemplo

La plantilla de ASP.NET Core crea algunos archivos de demostración que no vamos a utilizar. Se pueden eliminar

~~~bash
/usr/bin/rm --verbose --force Controllers/WeatherForecastController.cs
/usr/bin/rm --verbose --force WeatherForecast.cs
~~~

No elimines Program.cs, porque ya lo reemplazamos con nuestra configuración.

## 7. Compilar y ejecutar

Volvé al directorio raíz de la solución:

~~~bash
cd ../..
~~~

Compilá:

~~~bash
dotnet build Comercio.sln
~~~

Si todo está correcto, deberías obtener un resultado similar a:

~~~text
Restauración completada (0,5s)
  Comercio.Api net10.0 realizado correctamente (5,6s) → backend/Comercio.Api/bin/Debug/net10.0/Comercio.Api.dll

Compilación realizado correctamente en 6,5s
~~~

Ahora ejecutá el backend:

~~~bash
dotnet run --project backend/Comercio.Api --urls http://localhost:5080
~~~

En otra terminal, comprobá la conexión:

~~~bash
curl http://localhost:5080/api/health/database
~~~

Resultado esperado

~~~json
{
    "status": "ok",
    "database": "comercioLu"
}
~~~

Si obtenés ese resultado, significa que:

- ASP.NET Core está funcionando.
- Npgsql está correctamente instalado.
- La aplicación puede autenticarse en PostgreSQL.
- La base de datos comercio está accesible.
- El pool de conexiones está disponible para los futuros repositorios.

## 8. Estructura resultante

En este punto tendremos:

~~~text
comercio/
│
├── Comercio.sln
│
└── backend/
    │
    └── Comercio.Api/
        │
        ├── Comercio.Api.csproj
        ├── Program.cs
        ├── appsettings.json
        │
        ├── Controllers/
        │
        ├── Data/
        │
        ├── Models/
        │
        ├── Repositories/
        │
        └── Services/
~~~

La siguiente etapa será crear la primera clase de acceso a datos y un repositorio sencillo, para consultar los productos existentes en PostgreSQL.

Por ahora, te propongo ejecutar estos pasos y comprobar que el endpoint devuelve status: ok. Así nos aseguramos de que la infraestructura funciona antes de comenzar con las consultas SQL y las clases C# del sistema.

# Consultar los productos

Vamos a implementar una estructura sencilla, pero preparada para crecer:

1. Database.cs: centraliza la apertura de conexiones con PostgreSQL.
2. Product.cs: representa un producto en C#.
3. IProductRepository.cs: define las operaciones disponibles para consultar productos.
4. ProductRepository.cs: implementa las consultas SQL utilizando Npgsql.
5. ProductsController.cs: publica las consultas mediante HTTP REST.

Al finalizar podremos consultar los productos desde el navegador o con curl, por ejemplo:

GET http://localhost:5080/api/products
GET http://localhost:5080/api/products/1

Seguiremos utilizando SQL explícito, sin Entity Framework Core.

## 1. Clase de acceso a datos: Data/Database.cs

Aunque ya registramos NpgsqlDataSource en Program.cs, vamos a crear una pequeña clase que centralice la apertura de conexiones. De esta manera, los repositorios no necesitan conocer cómo se configura PostgreSQL.

Creá el archivo:

~~~archivo
backend/Comercio.Api/Data/Database.cs
~~~

Con el contenido:

~~~cs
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
~~~

La clase recibe NpgsqlDataSource mediante inyección de dependencias y lo utiliza para solicitar conexiones al pool.

Cada repositorio abrirá una conexión para realizar su operación y la liberará al terminar mediante await using.

## 2. Modelo: Models/Product.cs

Esta clase representa los datos de un producto.

Tomamos como referencia la estructura de la tabla products que veníamos utilizando:

- id
- category_id
- code
- barcode
- name
- description
- unit
- purchase_price
- sale_price
- stock
- min_stock
- active

Creá:

~~~archivo
backend/Comercio.Api/Models/Product.cs
~~~

~~~cs
namespace Comercio.Api.Models;

public sealed class Product
{
    public long Id { get; set; }

    public long? CategoryId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string? Barcode { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Unit { get; set; } = "unidad";

    public decimal PurchasePrice { get; set; }

    public decimal SalePrice { get; set; }

    public decimal Stock { get; set; }

    public decimal MinStock { get; set; }

    public bool Active { get; set; }
}
~~~

Una decisión importante: utilizamos decimal para precios y cantidades, no float ni double. Esto permite trabajar con los valores NUMERIC de PostgreSQL sin introducir los errores de precisión propios de los tipos binarios de punto flotante.

### 3. Interfaz del repositorio: Repositories/IProductRepository.cs

Vamos a separar la definición de las operaciones de su implementación.

Esto nos permitirá cambiar posteriormente la forma de acceder a los productos sin modificar los controladores que los utilizan.

Creá:

~~~archivo
backend/Comercio.Api/Repositories/IProductRepository.cs
~~~

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    );
}
~~~

Por ahora implementaremos dos operaciones:

- GetAllAsync(): devuelve todos los productos.
- GetByIdAsync(id): devuelve un producto específico o null si no existe.

## 4. Implementación: Repositories/ProductRepository.cs

Esta es la primera clase que ejecutará consultas SQL directamente sobre PostgreSQL.

Creá:

~~~archivo
backend/Comercio.Api/Repositories/ProductRepository.cs
~~~

~~~cs
using Comercio.Api.Data;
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
    // Obtener todos los productos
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
                active
            FROM products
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
    // Obtener un producto por su ID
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
                active
            FROM products
            WHERE id = @id;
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
    // Conversión de NpgsqlDataReader a Product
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

            Active = reader.GetBoolean(11)
        };
    }
}
~~~

Algunas consideraciones sobre esta implementación

### Consultas parametrizadas

En GetByIdAsync utilizamos:

~~~cs
command.Parameters.AddWithValue("id", id);
~~~

Esto evita concatenar directamente los valores recibidos en las consultas SQL y ayuda a prevenir inyecciones SQL.

### Liberación de recursos

Utilizamos await using para liberar automáticamente:

* La conexión.
* El comando.
* El lector de resultados.

La conexión vuelve al pool de Npgsql al finalizar la operación.

### Conversión de datos

MapProduct() centraliza la conversión de cada fila de PostgreSQL a un objeto Product. Así evitamos repetir el código de conversión en todas las consultas.

## 5. Registrar las clases en Program.cs

Ahora debemos indicarle a ASP.NET Core cómo crear las instancias de estas clases.

Buscá en Program.cs la sección donde registramos NpgsqlDataSource y agregá:

~~~cs
// ------------------------------------------------------------
// Acceso a datos y repositorios
// ------------------------------------------------------------

builder.Services.AddSingleton<Database>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
~~~

También agregá estos using al comienzo del archivo:

~~~cs
using Comercio.Api.Data;
using Comercio.Api.Repositories;
using Npgsql;
~~~

El registro de Database como Singleton es seguro porque depende de NpgsqlDataSource, que también es singleton.

El repositorio se registra como Scoped: se crea una instancia por solicitud HTTP.

## 6. Crear el controlador: Controllers/ProductsController.cs

El repositorio permite consultar productos desde C#, pero necesitamos exponer esas operaciones mediante HTTP.

Creá:

~~~archivo
backend/Comercio.Api/Controllers/ProductsController.cs
~~~

~~~cs
using Comercio.Api.Models;
using Comercio.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;

    public ProductsController(IProductRepository repository)
    {
        _repository = repository;
    }

    // GET /api/products

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetAll(
        CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllAsync(
            cancellationToken
        );

        return Ok(products);
    }

    // GET /api/products/123

    [HttpGet("{id:long}")]
    public async Task<ActionResult<Product>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(
            id,
            cancellationToken
        );

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }
}
~~~

El controlador no conoce las consultas SQL ni administra conexiones. Solamente utiliza la interfaz IProductRepository.

Esta separación nos permitirá incorporar posteriormente servicios de negocio sin mezclar responsabilidades.

## 7. Compilar y probar

Desde el directorio raíz de comercio/:

~~~bash
dotnet build Comercio.sln
~~~

Si la compilación termina correctamente, ejecutá:

~~~bash
dotnet run --project backend/Comercio.Api --urls http://localhost:5080
~~~

Consultar todos los productos

~~~bash
curl -i http://localhost:5080/api/products
~~~

La respuesta debería tener este formato:

~~~json
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 22:34:36 GMT
Server: Kestrel
Transfer-Encoding: chunked

[
    {
        "id": 1,
        "categoryId": 1,
        "code": "PROD001",
        "barcode": "7 790199 000013",
        "name": "Harina de trigo",
        "description": "Morixe",
        "unit": "unidad",
        "purchasePrice": 0.0000,
        "salePrice": 0.0000,
        "stock": 0.000,
        "minStock": 0.000,
        "active": true
    }
]
~~~

Los valores son ilustrativos: se devolverán los productos que realmente tengas cargados.

Consultar un producto específico

~~~bash
curl -i http://localhost:5080/api/products/1
~~~

Si existe, devuelve HTTP 200 OK con el producto.

Si no existe, devuelve HTTP 404 Not Found.

## 8. Estructura actual del proyecto

~~~text
comercio/
backend/Comercio.Api/
Program.cs
appsettings.json
Data/
Database.cs
Models/
Product.cs
Repositories/
IProductRepository.cs
ProductRepository.cs
Controllers/
ProductsController.cs
~~~

## 9. Próximo paso

Una vez que confirmemos que las consultas funcionan, propongo avanzar con el servicio ProductService.

Ese servicio será responsable de las reglas de negocio de los productos, por ejemplo:

* Validar códigos y códigos de barras.
* Controlar precios y cantidades.
* Verificar categorías.
* Administrar altas, modificaciones y bajas lógicas.
* Aplicar filtros y búsquedas.

También podremos incorporar paginación para no cargar todos los productos cuando el catálogo crezca.

Antes de avanzar, una comprobación importante: el código supone que los nombres y tipos de las columnas de products coinciden con el esquema que propusimos inicialmente. Si modificaste esa tabla, compartime la salida de:

~~~sql
\d+ public.products
~~~

Así podemos ajustar el modelo y el repositorio exactamente a tu estructura real.

# Capa intermedia: ProductService

Su responsabilidad será aplicar las reglas de negocio y coordinar las operaciones del repositorio.

La separación quedará así:

<div style="border: 1px solid #d1d5db; border-radius: 8px; padding: 16px; display: flex; flex-direction: column; gap: 12px;">
    <div style="background: rgba(59, 130, 246, 0.10); border-radius: 6px; padding: 16px; text-align: center;">
        <strong>ProductsController</strong>
        <div style="font-size: 13px; color: #6b7280; margin-top: 4px;">
            Recibe las solicitudes HTTP y genera las respuestas
        </div>
    </div>

    <div style="text-align: center; color: #6b7280;">↓</div>

    <div style="background: rgba(16, 185, 129, 0.10); border-radius: 6px; padding: 16px; text-align: center;">
        <strong>ProductService</strong>
        <div style="font-size: 13px; color: #6b7280; margin-top: 4px;">
            Aplica las reglas de negocio y coordina las operaciones
        </div>
    </div>

    <div style="text-align: center; color: #6b7280;">↓</div>

    <div style="background: rgba(245, 158, 11, 0.10); border-radius: 6px; padding: 16px; text-align: center;">
        <strong>IProductRepository / ProductRepository</strong>
        <div style="font-size: 13px; color: #6b7280; margin-top: 4px;">
            Ejecuta las consultas SQL
        </div>
    </div>

    <div style="text-align: center; color: #6b7280;">↓</div>

    <div style="background: rgba(148, 163, 184, 0.12); border-radius: 6px; padding: 16px; text-align: center;">
        <strong>PostgreSQL</strong>
        <div style="font-size: 13px; color: #6b7280; margin-top: 4px;">
            Almacena los productos
        </div>
    </div>
</div>

Por ahora implementaremos las operaciones de consulta que ya tenemos. Dejaremos preparada la estructura para incorporar altas, modificaciones, bajas lógicas y validaciones de productos en las siguientes etapas.

## 1. Crear la interfaz IProductService.cs

Dentro de backend/Comercio.Api/Services/, creá el archivo:

IProductService.cs

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Services;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    );
}
~~~

Esta interfaz define las operaciones que los controladores pueden solicitar al servicio, sin conocer su implementación.

## 2. Crear ProductService.cs

En el mismo directorio, creá:

Services/ProductService.cs

~~~cs
using Comercio.Api.Models;
using Comercio.Api.Repositories;

namespace Comercio.Api.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    // --------------------------------------------------------
    // Obtener todos los productos
    // --------------------------------------------------------

    public Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }

    // --------------------------------------------------------
    // Obtener un producto por su ID
    // --------------------------------------------------------

    public Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(id),
                "El identificador del producto debe ser mayor que cero."
            );
        }

        return _repository.GetByIdAsync(
            id,
            cancellationToken
        );
    }
}
~~~

### ¿Por qué el servicio todavía es pequeño?

Actualmente, las consultas no requieren demasiadas reglas de negocio. Sin embargo, cuando incorporemos las operaciones de escritura, el servicio será el lugar donde implementaremos validaciones como:

* El código del producto no puede estar vacío.
* El nombre es obligatorio.
* Los precios no pueden ser negativos.
* La categoría debe existir.
* No se puede asignar un código de barras duplicado.
* Las bajas de productos deben ser lógicas, no eliminar registros que tengan movimientos históricos.

No conviene colocar estas reglas dentro del controlador ni del repositorio.

## 3. Modificar ProductsController.cs

Ahora el controlador dejará de depender directamente de IProductRepository y utilizará IProductService.

Reemplazá el contenido de:

Controllers/ProductsController.cs

por el siguiente:

~~~cs
using Comercio.Api.Models;
using Comercio.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // --------------------------------------------------------
    // GET /api/products
    // Obtener todos los productos
    // --------------------------------------------------------

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetAll(
        CancellationToken cancellationToken)
    {
        var products = await _service.GetAllAsync(
            cancellationToken
        );

        return Ok(products);
    }

    // --------------------------------------------------------
    // GET /api/products/123
    // Obtener un producto por su ID
    // --------------------------------------------------------

    [HttpGet("{id:long}")]
    public async Task<ActionResult<Product>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                error = "El identificador debe ser mayor que cero."
            });
        }

        var product = await _service.GetByIdAsync(
            id,
            cancellationToken
        );

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }
}
~~~

La comprobación del identificador en el controlador permite devolver HTTP 400 Bad Request. La comprobación que también incorporamos en el servicio actúa como protección para otros componentes que puedan utilizarlo directamente.

## 4. Registrar el servicio en Program.cs

Agregá el registro de IProductService y ProductService en la sección de dependencias:

~~~cs
// ------------------------------------------------------------
// Acceso a datos, repositorios y servicios
// ------------------------------------------------------------

builder.Services.AddSingleton<Database>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped<IProductService, ProductService>();
~~~

Asegurate de tener estos using al principio de Program.cs:

~~~cs
using Comercio.Api.Data;
using Comercio.Api.Repositories;
using Comercio.Api.Services;
using Npgsql;
~~~

No necesitamos modificar Database.cs, Product.cs ni ProductRepository.cs.

## 5. Compilar y probar

Desde el directorio raíz de la solución:

~~~bash
dotnet build Comercio.sln
~~~

Si la compilación es correcta, ejecutá:

~~~bash
dotnet run --project backend/Comercio.Api --urls http://localhost:5080
~~~

Probemos los tres casos posibles.

A. Obtener todos los productos

~~~bash
curl -i http://localhost:5080/api/products
~~~

Resultado esperado: 200 OK.

B. Obtener un producto existente

~~~bash
curl -i http://localhost:5080/api/products/1
~~~

Resultado esperado: 200 OK, si existe el producto con ID 1.

C. Obtener un producto inexistente

~~~bash
curl -i http://localhost:5080/api/products/999999
~~~

Resultado esperado: 404 Not Found.

También podemos comprobar la validación:

~~~bash
curl -i http://localhost:5080/api/products/0
~~~

Resultado esperado: 400 Bad Request.

## 6. Estructura actualizada

La estructura del proyecto queda así:

~~~text
comercio/
│
├── Comercio.sln
│
└── backend/
    │
    └── Comercio.Api/
        │
        ├── Comercio.Api.csproj
        ├── Program.cs
        ├── appsettings.json
        │
        ├── Controllers/
        │   └── ProductsController.cs
        │
        ├── Data/
        │   └── Database.cs
        │
        ├── Models/
        │   └── Product.cs
        │
        ├── Repositories/
        │   ├── IProductRepository.cs
        │   └── ProductRepository.cs
        │
        └── Services/
            ├── IProductService.cs
            └── ProductService.cs
~~~

## 7. Próximo paso: operaciones CRUD de productos

Una vez comprobado el funcionamiento de ProductService, propongo completar el módulo de productos con las operaciones de escritura:

| Operación       | Método HTTP | Endpoint           |
|-----------------|-------------|--------------------|
| Consultar todos | GET         | /api/products      |
| Consultar uno   | GET         | /api/products/{id} |
| Crear           | POST        | /api/products      |
| Modificar       | PUT         | /api/products/{id} |
| Dar de baja     | DELETE      | /api/products/{id} |

Para la baja utilizaremos active = false, conservando los registros y sus referencias históricas.

También incorporaremos validaciones de códigos, códigos de barras, precios y categorías, y transacciones cuando una operación involucre más de una modificación en PostgreSQL.

Una vez que confirmes que esta etapa compila y funciona, podemos implementar el alta de productos (POST) como primera operación de escritura, incluyendo su validación y el manejo de códigos duplicados.

# CRUD de productos

Vamos a completar el módulo de productos con las cuatro operaciones CRUD:

* Create: crear un producto.
* Read: consultar productos y consultar uno por su identificador.
* Update: modificar un producto.
* Delete: dar de baja un producto.

Mantendremos la arquitectura que ya implementamos: el controlador recibe las solicitudes, ProductService aplica las reglas de negocio y ProductRepository ejecuta las consultas SQL.

Hay dos decisiones importantes para este módulo:

1. Las bajas serán lógicas: modificaremos active = false, sin eliminar físicamente el registro. Así conservamos las referencias históricas de ventas y movimientos de stock.
2. El stock no se modificará desde el CRUD: al crear un producto comenzará en cero. Las modificaciones de existencias se harán posteriormente mediante el módulo de inventario y sus movimientos.

## 1. Crear el modelo de entrada ProductWriteRequest.cs

No conviene utilizar directamente Product para recibir los datos enviados por el navegador. El modelo Product representa los datos almacenados, mientras que este nuevo modelo representa los datos que el usuario puede enviar para crear o modificar un producto.

Creá el directorio:

~~~bash
mkdir -p backend/Comercio.Api/Models/Requests
~~~

~~~archivo
Models/Requests/ProductWriteRequest.cs
~~~

~~~cs
using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class ProductWriteRequest
{
    public long? CategoryId { get; set; }

    [Required]
    [StringLength(40)]
    public string Code { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Barcode { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    [Required]
    [StringLength(20)]
    public string Unit { get; set; } = "unidad";

    [Range(typeof(decimal), "0", "9999999999.9999")]
    public decimal PurchasePrice { get; set; }

    [Range(typeof(decimal), "0", "9999999999.9999")]
    public decimal SalePrice { get; set; }

    [Range(typeof(decimal), "0", "99999999999.999")]
    public decimal MinStock { get; set; }
}
~~~

Las anotaciones permiten que ASP.NET Core valide automáticamente los datos recibidos. Por ejemplo, si falta el nombre o el código, o si un precio es negativo, devolverá 400 Bad Request.

Fijate que no incluimos Id, Stock ni Active: son valores que administra el backend.

## 2. Crear excepciones específicas

Necesitamos distinguir dos situaciones que pueden producir errores durante las operaciones:

* Código o código de barras duplicado.
* Categoría inexistente.

Creá el directorio:

~~~bash
mkdir -p backend/Comercio.Api/Exceptions
~~~

Archivo Exceptions/ProductConflictException.cs:

~~~cs
namespace Comercio.Api.Exceptions;

public sealed class ProductConflictException : Exception
{
    public ProductConflictException(string message)
        : base(message)
    {
    }
}
~~~

Archivo Exceptions/ProductCategoryNotFoundException.cs:

~~~cs
namespace Comercio.Api.Exceptions;

public sealed class ProductCategoryNotFoundException : Exception
{
    public ProductCategoryNotFoundException(long categoryId)
        : base($"No existe la categoría con ID {categoryId}.")
    {
    }
}
~~~

De esta manera, el repositorio podrá traducir determinadas restricciones de PostgreSQL en excepciones que el servicio y el controlador puedan interpretar.

## 3. Ampliar IProductRepository.cs

Vamos a agregar las operaciones para insertar, modificar, dar de baja y comprobar la existencia de categorías.

Reemplazá el contenido de:

Repositories/IProductRepository.cs

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    );

    Task<Product> CreateAsync(
        Product product,
        CancellationToken cancellationToken = default
    );

    Task<bool> UpdateAsync(
        long id,
        Product product,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeactivateAsync(
        long id,
        CancellationToken cancellationToken = default
    );

    Task<bool> CategoryExistsAsync(
        long categoryId,
        CancellationToken cancellationToken = default
    );
}
~~~

Los métodos UpdateAsync y DeactivateAsync devuelven bool:

* true: la operación afectó un producto.
* false: el producto no existe o ya está dado de baja.

## 4. Ampliar ProductRepository.cs

Ahora implementaremos las consultas SQL.

Reemplazá el contenido de:

Repositories/ProductRepository.cs

~~~cs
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
                active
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
                active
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
                min_stock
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
                @min_stock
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
                TranslateWriteException(ex);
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
                min_stock = @min_stock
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
            TranslateWriteException(ex);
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
    }

    // --------------------------------------------------------
    // Traducir errores de restricciones PostgreSQL
    // --------------------------------------------------------

    private static void TranslateWriteException(
        PostgresException ex)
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
            throw new ProductCategoryNotFoundException(0);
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

            Active = reader.GetBoolean(11)
        };
    }
}
~~~

Dos detalles sobre esta implementación:

* CreateAsync no inserta stock: PostgreSQL utiliza el valor predeterminado 0 definido en la tabla.
* UpdateAsync tampoco modifica stock ni active. Por lo tanto, actualizar los datos comerciales no altera las existencias ni reactiva accidentalmente un producto.

La consulta de categorías comprueba que la categoría exista y esté activa. La clave foránea de PostgreSQL sigue siendo la protección definitiva ante modificaciones concurrentes.

Una precisión para el tratamiento de errores: el nombre products_category_id_fkey corresponde al nombre generado habitualmente por PostgreSQL para esa restricción. Si tu tabla tiene una restricción con otro nombre, habrá que ajustar esa comparación.

## 5. Ampliar IProductService.cs

Reemplazá su contenido por:

~~~cs
using Comercio.Api.Models;
using Comercio.Api.Models.Requests;

namespace Comercio.Api.Services;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    );

    Task<Product> CreateAsync(
        ProductWriteRequest request,
        CancellationToken cancellationToken = default
    );

    Task<bool> UpdateAsync(
        long id,
        ProductWriteRequest request,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeactivateAsync(
        long id,
        CancellationToken cancellationToken = default
    );
}
~~~

## 6. Ampliar ProductService.cs

El servicio será responsable de comprobar las categorías, normalizar las cadenas y construir el objeto Product que recibirá el repositorio.

Reemplazá su contenido por:

~~~cs
using Comercio.Api.Exceptions;
using Comercio.Api.Models;
using Comercio.Api.Models.Requests;
using Comercio.Api.Repositories;

namespace Comercio.Api.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    // --------------------------------------------------------
    // Obtener todos los productos
    // --------------------------------------------------------

    public Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }

    // --------------------------------------------------------
    // Obtener un producto por su ID
    // --------------------------------------------------------

    public Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        return _repository.GetByIdAsync(
            id,
            cancellationToken
        );
    }

    // --------------------------------------------------------
    // Crear un producto
    // --------------------------------------------------------

    public async Task<Product> CreateAsync(
        ProductWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        await ValidateCategoryAsync(
            request.CategoryId,
            cancellationToken
        );

        var product = MapRequest(request);

        return await _repository.CreateAsync(
            product,
            cancellationToken
        );
    }

    // --------------------------------------------------------
    // Modificar un producto
    // --------------------------------------------------------

    public async Task<bool> UpdateAsync(
        long id,
        ProductWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        await ValidateCategoryAsync(
            request.CategoryId,
            cancellationToken
        );

        var product = MapRequest(request);

        return await _repository.UpdateAsync(
            id,
            product,
            cancellationToken
        );
    }

    // --------------------------------------------------------
    // Dar de baja un producto
    // --------------------------------------------------------

    public Task<bool> DeactivateAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        return _repository.DeactivateAsync(
            id,
            cancellationToken
        );
    }

    // --------------------------------------------------------
    // Validar identificador
    // --------------------------------------------------------

    private static void ValidateId(long id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(id),
                "El identificador debe ser mayor que cero."
            );
        }
    }

    // --------------------------------------------------------
    // Validar categoría
    // --------------------------------------------------------

    private async Task ValidateCategoryAsync(
        long? categoryId,
        CancellationToken cancellationToken)
    {
        if (categoryId is null)
        {
            return;
        }

        if (categoryId <= 0)
        {
            throw new ProductCategoryNotFoundException(
                categoryId.Value
            );
        }

        var exists = await _repository.CategoryExistsAsync(
            categoryId.Value,
            cancellationToken
        );

        if (!exists)
        {
            throw new ProductCategoryNotFoundException(
                categoryId.Value
            );
        }
    }

    // --------------------------------------------------------
    // Convertir solicitud en modelo Product
    // --------------------------------------------------------

    private static Product MapRequest(
        ProductWriteRequest request)
    {
        return new Product
        {
            CategoryId = request.CategoryId,

            Code = request.Code.Trim(),

            Barcode = NormalizeOptionalString(request.Barcode),

            Name = request.Name.Trim(),

            Description = NormalizeOptionalString(
                request.Description
            ),

            Unit = request.Unit.Trim(),

            PurchasePrice = request.PurchasePrice,

            SalePrice = request.SalePrice,

            MinStock = request.MinStock
        };
    }

    private static string? NormalizeOptionalString(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
~~~

## 7. Actualizar ProductsController.cs

Finalmente, exponemos las operaciones mediante los métodos HTTP correspondientes.

Reemplazá el contenido de:

Controllers/ProductsController.cs

~~~cs
using Comercio.Api.Exceptions;
using Comercio.Api.Models;
using Comercio.Api.Models.Requests;
using Comercio.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // --------------------------------------------------------
    // GET /api/products
    // --------------------------------------------------------

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetAll(
        CancellationToken cancellationToken)
    {
        var products = await _service.GetAllAsync(
            cancellationToken
        );

        return Ok(products);
    }

    // --------------------------------------------------------
    // GET /api/products/{id}
    // --------------------------------------------------------

    [HttpGet("{id:long}")]
    public async Task<ActionResult<Product>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                error = "El identificador debe ser mayor que cero."
            });
        }

        var product = await _service.GetByIdAsync(
            id,
            cancellationToken
        );

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    // --------------------------------------------------------
    // POST /api/products
    // --------------------------------------------------------

    [HttpPost]
    public async Task<ActionResult<Product>> Create(
        ProductWriteRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var product = await _service.CreateAsync(
                request,
                cancellationToken
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                product
            );
        }
        catch (ProductConflictException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (ProductCategoryNotFoundException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // --------------------------------------------------------
    // PUT /api/products/{id}
    // --------------------------------------------------------

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        long id,
        ProductWriteRequest request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                error = "El identificador debe ser mayor que cero."
            });
        }

        try
        {
            var updated = await _service.UpdateAsync(
                id,
                request,
                cancellationToken
            );

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (ProductConflictException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (ProductCategoryNotFoundException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // --------------------------------------------------------
    // DELETE /api/products/{id}
    // Baja lógica
    // --------------------------------------------------------

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Deactivate(
        long id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                error = "El identificador debe ser mayor que cero."
            });
        }

        var deactivated = await _service.DeactivateAsync(
            id,
            cancellationToken
        );

        if (!deactivated)
        {
            return NotFound();
        }

        return NoContent();
    }
}
~~~

## 8. Una pequeña corrección en el tratamiento de errores

En ProductRepository.cs, vamos a mejorar el método TranslateWriteException para que, si PostgreSQL detecta que una categoría fue eliminada entre la validación y la escritura, podamos informar el identificador correcto.

En los dos lugares donde aparece:

~~~cs
TranslateWriteException(ex);
~~~

reemplazalo por:

~~~cs
TranslateWriteException(ex, product.CategoryId);
~~~

Y reemplazá el método completo por:

~~~cs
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
~~~

## 9. Compilar el proyecto

Desde el directorio raíz:

~~~bash
dotnet build Comercio.sln
~~~

Si todo está correcto, ejecutá:

~~~bash
dotnet run --project backend/Comercio.Api --urls http://localhost:5080
~~~

## 10. Probar las operaciones CRUD

Vamos a probar cada operación utilizando curl.

Para simplificar, usaremos categoryId: null, de modo que no dependamos de conocer los identificadores de las categorías existentes.

### A. Crear un producto — POST

~~~bash
curl -i -X POST \
    http://localhost:5080/api/products \
    -H "Content-Type: application/json" \
    -d '{
        "categoryId": null,
        "code": "PRUEBA001",
        "barcode": "779000000001",
        "name": "Producto de prueba",
        "description": "Producto para comprobar el CRUD",
        "unit": "unidad",
        "purchasePrice": 1000.00,
        "salePrice": 1500.00,
        "minStock": 5.000
    }'
~~~

Resultado esperado:

~~~text
201 Created
~~~

La respuesta incluirá el producto creado, su identificador y el stock inicial en cero.

### B. Consultar todos los productos — GET

~~~bass
curl -i http://localhost:5080/api/products
~~~

Resultado esperado: 200 OK.

La consulta devuelve solamente productos activos.

### C. Consultar un producto — GET

~~~bash
curl -i http://localhost:5080/api/products/1
~~~

Resultado esperado: 200 OK, si existe el producto con ID 1.

### D. Modificar un producto — PUT

~~~bash
curl -i -X PUT \
    http://localhost:5080/api/products/1 \
    -H "Content-Type: application/json" \
    -d '{
        "categoryId": null,
        "code": "PRUEBA001",
        "barcode": "779000000001",
        "name": "Producto de prueba modificado",
        "description": "Descripción actualizada",
        "unit": "unidad",
        "purchasePrice": 1200.00,
        "salePrice": 1800.00,
        "minStock": 8.000
    }'
~~~

Resultado esperado: 204 No Content.

### E. Dar de baja un producto — DELETE

~~~bash
curl -i -X DELETE \
    http://localhost:5080/api/products/1
~~~

Resultado esperado: 204 No Content.

El registro seguirá existiendo en PostgreSQL, pero tendrá active = false y ya no aparecerá en las consultas normales del catálogo.

Importante: utilizá el identificador que realmente devolvió el POST, no necesariamente el ID 1.

## 11. Respuestas HTTP previstas

| Situación                  | Código HTTP |
|----------------------------|-------------|
| Producto creado            | 201         |
| Consulta correcta          | 200         |
| Modificación correcta      | 204         |
| Baja correcta              | 204         |
| Datos inválidos            | 400         |
| Producto inexistente       | 404         |
| Código duplicado           | 409         |
| Código de barras duplicado | 409         |

## 12. Estructura actualizada

Comercio.Api/

 Controllers/

ProductsController.cs
 Data/

Database.cs
 Exceptions/

ProductConflictException.cs

ProductCategoryNotFoundException.cs
 Models/

Product.cs
Requests/ProductWriteRequest.cs

 Repositories/

IProductRepository.cs

ProductRepository.cs
 Services/

IProductService.cs

ProductService.cs

## 13. Qué conviene implementar después

Con el CRUD tendremos resuelta la administración básica de productos, pero hay dos aspectos que conviene desarrollar antes de utilizarlo desde la interfaz de facturación:

1. Búsqueda y paginación: consultar por código, código de barras, nombre y categoría, sin cargar todo el catálogo.
2. Inventario: registrar entradas, salidas y ajustes mediante stock_movements, actualizando products.stock dentro de transacciones PostgreSQL.

Mi recomendación es continuar con la búsqueda y paginación de productos. Será especialmente útil cuando conectemos el frontend y necesitemos localizar rápidamente un producto mediante su código de barras o nombre.

# Ampliación del módulo de productos

Vamos a implementar la búsqueda y paginación sobre el endpoint GET /api/products.

## 1. Comportamiento que tendrá la búsqueda

El endpoint permitirá combinar estos parámetros:

| Parámetro  | Función                                     | Valor predeterminado |
|------------|---------------------------------------------|----------------------|
| q          | Busca por código, código de barras o nombre | Sin filtro           |
| categoryId | Filtra por categoría                        | Sin filtro           |
| page       | Número de página                            | 1                    |
| pageSize   | Cantidad de productos por página            | 20                   |

Por ejemplo:

~~~http
GET /api/products?q=leche&page=1&pageSize=20
~~~

O combinando búsqueda y categoría:

~~~http
GET /api/products?q=entera&categoryId=3&page=2&pageSize=10
~~~

La respuesta tendrá esta estructura:

~~~json
{
  "items": [
    {
      "id": 15,
      "code": "PROD001",
      "barcode": "7790001234567",
      "name": "Leche entera",
      "salePrice": 1500.00,
      "stock": 25.000
    }
  ],
  "page": 1,
  "pageSize": 20,
  "totalItems": 43,
  "totalPages": 3
}
~~~

Los valores de totalItems y totalPages permitirán construir posteriormente los controles de navegación en el frontend.

Criterios de implementación:

* La búsqueda será insensible a mayúsculas y minúsculas.
* Se buscarán coincidencias parciales.
* Solo se incluirán productos activos, como en el listado actual.
* La paginación se realizará en PostgreSQL mediante LIMIT y OFFSET, no en memoria.
* El tamaño máximo de página será de 100 productos.

## 2. Crear el modelo de parámetros de búsqueda

Creá el archivo:

~~~archivo
backend/Comercio.Api/Models/Requests/ProductSearchRequest.cs
~~~

~~~cs
using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class ProductSearchRequest
{
    public string? Q { get; set; }

    [Range(1, long.MaxValue)]
    public long? CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
~~~

## 3. Crear el modelo de respuesta paginada

Creá el directorio Models/Responses si todavía no existe:

~~~bash
mkdir -p backend/Comercio.Api/Models/Responses
~~~

Creá el archivo:

~~~archivo
backend/Comercio.Api/Models/Responses/PagedResult.cs
~~~

~~~cs
namespace Comercio.Api.Models.Responses;

public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public long TotalItems { get; set; }
    public long TotalPages { get; set; }
}
~~~

Este modelo será reutilizable para otros módulos, por ejemplo categorías, clientes y proveedores.

## 4. Modificar IProductRepository.cs

Agregá el siguiente método a la interfaz, sin quitar los métodos CRUD existentes:

~~~cs
Task<(IReadOnlyList<Product> Items, long TotalItems)> SearchAsync(
    string? search,
    long? categoryId,
    int pageSize,
    long offset,
    CancellationToken cancellationToken = default);
~~~

La interfaz necesitará seguir teniendo:

~~~cs
using Comercio.Api.Models;
~~~

## 5. Implementar la búsqueda en ProductRepository.cs

Agregá estos using al comienzo del archivo:

~~~cs
using NpgsqlTypes;
~~~

Y agregá el siguiente método dentro de la clase ProductRepository:

~~~cs
public async Task<(IReadOnlyList<Product> Items, long TotalItems)>
    SearchAsync(
        string? search,
        long? categoryId,
        int pageSize,
        long offset,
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
          );
        """;

    const string selectSql = """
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
            active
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
        ORDER BY name, id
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
~~~

Además, agregá este método auxiliar dentro de la misma clase:

~~~cs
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
~~~

Observación: este código reutiliza el método MapProduct(reader) que ya tenemos implementado en ProductRepository.cs. También presupone que el campo de conexión de esa clase se llama _database, como en la implementación anterior.

La consulta utiliza ILIKE de PostgreSQL para realizar búsquedas sin distinguir mayúsculas y minúsculas.

## 6. Modificar IProductService.cs

Agregá el método de búsqueda:

~~~cs
Task<PagedResult<Product>> SearchAsync(
    ProductSearchRequest request,
    CancellationToken cancellationToken = default);
~~~

Incorporá estos using:

~~~cs
using Comercio.Api.Models.Requests;
using Comercio.Api.Models.Responses;
~~~

Conservá los demás métodos de la interfaz.

## 7. Implementar la búsqueda en ProductService.cs

Agregá los mismos using:

~~~cs
using Comercio.Api.Models.Requests;
using Comercio.Api.Models.Responses;
~~~

Y agregá este método dentro de ProductService:

~~~cs
public async Task<PagedResult<Product>> SearchAsync(
    ProductSearchRequest request,
    CancellationToken cancellationToken = default)
{
    if (request.Page < 1)
        throw new ArgumentOutOfRangeException(nameof(request.Page));

    if (request.PageSize < 1 || request.PageSize > 100)
        throw new ArgumentOutOfRangeException(nameof(request.PageSize));

    if (request.CategoryId is <= 0)
        throw new ArgumentOutOfRangeException(nameof(request.CategoryId));

    string? search = string.IsNullOrWhiteSpace(request.Q)
        ? null
        : request.Q.Trim();

    long offset = (long)(request.Page - 1) * request.PageSize;

    var (items, totalItems) =
        await _productRepository.SearchAsync(
            search,
            request.CategoryId,
            request.PageSize,
            offset,
            cancellationToken);

    long totalPages = totalItems == 0
        ? 0
        : (totalItems + request.PageSize - 1) / request.PageSize;

    return new PagedResult<Product>
    {
        Items = items,
        Page = request.Page,
        PageSize = request.PageSize,
        TotalItems = totalItems,
        TotalPages = totalPages
    };
}
~~~

El servicio normaliza el texto de búsqueda, calcula el desplazamiento y prepara la respuesta paginada.

## 8. Modificar ProductsController.cs

En el controlador, agregá:

~~~cs
using Comercio.Api.Models.Requests;
~~~

Reemplazá el método GET que actualmente devuelve todos los productos por este:

~~~cs
[HttpGet]
public async Task<IActionResult> GetAll(
    [FromQuery] ProductSearchRequest request,
    CancellationToken cancellationToken)
{
    var result = await _productService.SearchAsync(
        request,
        cancellationToken);

    return Ok(result);
}
~~~

Mantenemos el nombre GetAll para no modificar innecesariamente el resto del controlador. La ruta continúa siendo GET /api/products.

## 9. Compilar, ejecutar y probar

Desde el directorio raíz de la solución:

~~~bash
cd /home/llopez/Projects/aplicWebdotnet10/
dotnet clean backend/Comercio.Api/Comercio.Api.csproj
dotnet restore backend/Comercio.Api/Comercio.Api.csproj
dotnet build backend/Comercio.Api/Comercio.Api.csproj
dotnet run --project backend/Comercio.Api/Comercio.Api.csproj
~~~

Abrí el navegador "Google Chrome", en la dirección "https://www.luislopez.com.ar/comercioLu/index.html" indicada por Kestrel.

Probá las siguientes consultas desde otra terminal.

A. Listar los primeros 20 productos:

~~~bash
curl "http://localhost:5080/api/products"
~~~

B. Buscar productos por nombre:

~~~bash
curl "http://localhost:5080/api/products?q=leche"
~~~

C. Buscar por código:

~~~bash
curl "http://localhost:5080/api/products?q=PROD001"
~~~

D. Filtrar por categoría:

~~~bash
curl "http://localhost:5080/api/products?categoryId=3"
~~~

E. Consultar la segunda página, con 10 productos:

~~~bash
curl "http://localhost:5080/api/products?page=2&pageSize=10"
~~~

F. Combinar búsqueda, categoría y paginación:

~~~bash
curl "http://localhost:5080/api/products?q=leche&categoryId=3&page=2&pageSize=10"
~~~

G. Consultar una página inválida:

~~~bash
curl "http://localhost:5080/api/products?page=0"
~~~

En este último caso, ASP.NET Core debería devolver HTTP 400 por la validación del modelo.

## 10. Estructura actualizada

Con estos cambios, la estructura del módulo queda así:

~~~text
Comercio.Api/
├── Controllers/
│   └── ProductsController.cs
│
├── Data/
│   └── Database.cs
│
├── Exceptions/
│   ├── ProductConflictException.cs
│   └── ProductCategoryNotFoundException.cs
│
├── Models/
│   ├── Requests/
│   │   ├── ProductWriteRequest.cs
│   │   └── ProductSearchRequest.cs
│   │
│   ├── Responses/
│   │   └── PagedResult.cs
│   │
│   └── Product.cs
│
├── Repositories/
│   ├── IProductRepository.cs
│   └── ProductRepository.cs
│
└── Services/
    ├── IProductService.cs
    └── ProductService.cs
~~~

Una consideración importante: actualmente hacemos dos consultas SQL independientes: una para contar los resultados y otra para obtener los productos. Para el uso habitual de esta aplicación es una implementación sencilla y adecuada. Si más adelante necesitamos garantizar que ambas consultas reflejen exactamente el mismo estado de la base de datos ante escrituras concurrentes, podremos ejecutarlas dentro de una transacción con el aislamiento apropiado.

Cuando termines de implementar y probar estos cambios, podemos avanzar con el frontend: búsqueda dinámica, tabla de productos y controles de paginación utilizando JavaScript sin frameworks.

# Ejecutar

Para ejecutar la aplicación completa:

~~~bash
cd /home/llopez/Projects/aplicWebdotnet10
dotnet run --project backend/Comercio.Api
~~~
