# Front End

## Ejecutar aplicación

~~~bash
cd /home/llopez/Projects/aplicWebdotnet10/
dotnet clean Comercio.sln
dotnet build Comercio.sln
dotnet run --project backend/Comercio.Api
~~~

## Pantalla Productos

Vamos a comenzar por la pantalla de listado y búsqueda de productos, conectada directamente con la API que acabamos de implementar.

Mantendremos las tecnologías que elegimos para el proyecto:

* HTML5 para la estructura.
* CSS3 para la presentación.
* JavaScript ES6+ sin frameworks.
* fetch() para comunicarnos con ASP.NET Core.
* PostgreSQL seguirá siendo accesible exclusivamente desde el backend.

La primera pantalla tendrá búsqueda por código, código de barras o nombre, paginación, selección del tamaño de página y visualización de precios y existencias.

## Agregar un nuevo producto

Los datos del producto que debemos disponer para darlo de alta son:

* Categoría: Infusiones
* Código: YMN417
* Código de barras: 7 790070 507280
* Nombre: Yerba Nobleza Gaucha
* Descripción: Selección (tradicional, elaborada con palo, molienda media)
Molinos Río de la Plata
Origen: Misiones, Argentina
Sin TACC, libre de gluten, estacionamiento natural 18 meses
* Unidad: Kg
* Precio de compra: 1750.00
* Precio de venta: 3562.50
* Existencia mínima: 4

## 1. Estructura del frontend

Vamos a utilizar wwwroot, que es el directorio convencional de archivos estáticos de ASP.NET Core.

Dentro de backend/Comercio.Api/, creá esta estructura:

~~~text
wwwroot/
├── index.html
├── css/
│   └── site.css
└── js/
    └── products.js
~~~

Podés crear los directorios desde la terminal:

~~~bash
mkdir -p backend/Comercio.Api/wwwroot/css
mkdir -p backend/Comercio.Api/wwwroot/js
~~~

## 2. Habilitar archivos estáticos en ASP.NET Core

Abrí:

~~~archivo
backend/Comercio.Api/Program.cs
~~~

Antes de app.MapControllers(), agregá:

~~~cs
app.UseDefaultFiles();
app.UseStaticFiles();
~~~

Por ejemplo, la parte final de Program.cs debería tener este orden:

~~~cs
app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
~~~

UseDefaultFiles() permite que al ingresar a la dirección principal del servidor se entregue automáticamente index.html.

UseStaticFiles() habilita la publicación de HTML, CSS, JavaScript e imágenes.

No necesitamos configurar CORS porque el frontend y la API se servirán desde el mismo origen.

## 3. Crear index.html

Archivo: backend/Comercio.Api/wwwroot/index.html

~~~html
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">

    <meta name="viewport"
          content="width=device-width, initial-scale=1.0">

    <meta name="description"
          content="Sistema de gestión comercial">

    <title>Comercio - Productos</title>

    <link rel="stylesheet" href="/css/site.css">

    <script src="/js/products.js" defer></script>
</head>

<body>

    <header class="main-header">
        <div class="container">
            <h1>Comercio</h1>
            <span class="header-subtitle">Gestión comercial</span>
        </div>
    </header>

    <main class="container">

        <section class="page-heading">
            <div>
                <h2>Productos</h2>
                <p>Consulta y búsqueda de productos registrados.</p>
            </div>
        </section>

        <section class="products-panel">

            <div class="search-toolbar">

                <div class="search-field">
                    <label for="searchInput">
                        Buscar productos
                    </label>

                    <input
                        type="search"
                        id="searchInput"
                        placeholder="Código, código de barras o nombre..."
                        autocomplete="off">
                </div>

                <div class="page-size-field">
                    <label for="pageSize">
                        Productos por página
                    </label>

                    <select id="pageSize">
                        <option value="10">10</option>
                        <option value="20" selected>20</option>
                        <option value="50">50</option>
                        <option value="100">100</option>
                    </select>
                </div>

            </div>

            <div id="statusMessage"
                 class="status-message"
                 role="status"
                 aria-live="polite">
            </div>

            <div class="table-container">

                <table class="products-table">

                    <thead>
                        <tr>
                            <th>Código</th>
                            <th>Descripción</th>
                            <th>Código de barras</th>
                            <th class="numeric">Precio de venta</th>
                            <th class="numeric">Existencia</th>
                        </tr>
                    </thead>

                    <tbody id="productsTableBody">
                    </tbody>

                </table>

            </div>

            <div class="pagination">

                <div id="paginationInfo"
                     class="pagination-info">
                </div>

                <div class="pagination-controls">

                    <button
                        type="button"
                        id="previousPage"
                        disabled>
                        Anterior
                    </button>

                    <span id="currentPage">
                        Página 1
                    </span>

                    <button
                        type="button"
                        id="nextPage"
                        disabled>
                        Siguiente
                    </button>

                </div>

            </div>

        </section>

    </main>

    <footer class="main-footer">
        <div class="container">
            Sistema de gestión comercial
        </div>
    </footer>

</body>
</html>
~~~

## 4. Crear site.css

Archivo: backend/Comercio.Api/wwwroot/css/site.css

~~~css
:root {
    font-family: Arial, Helvetica, sans-serif;
    color: #252525;
    background-color: #f4f5f7;
}

* {
    box-sizing: border-box;
}

body {
    margin: 0;
    min-width: 320px;
}

.container {
    width: min(1200px, calc(100% - 32px));
    margin: 0 auto;
}

/* Encabezado */

.main-header {
    background-color: #263747;
    color: white;
    padding: 18px 0;
}

.main-header .container {
    display: flex;
    align-items: baseline;
    gap: 18px;
}

.main-header h1 {
    margin: 0;
    font-size: 25px;
}

.header-subtitle {
    color: #cbd5df;
    font-size: 14px;
}

/* Título de página */

.page-heading {
    margin: 30px 0 22px;
}

.page-heading h2 {
    margin: 0 0 7px;
    font-size: 24px;
}

.page-heading p {
    margin: 0;
    color: #68737e;
    font-size: 14px;
}

/* Panel principal */

.products-panel {
    background-color: white;
    border: 1px solid #dfe3e8;
    border-radius: 6px;
    padding: 22px;
}

/* Búsqueda */

.search-toolbar {
    display: flex;
    align-items: end;
    gap: 20px;
    margin-bottom: 20px;
}

.search-field {
    flex: 1;
}

.page-size-field {
    width: 180px;
}

.search-field label,
.page-size-field label {
    display: block;
    margin-bottom: 7px;
    font-size: 13px;
    font-weight: bold;
}

input,
select {
    width: 100%;
    height: 39px;
    padding: 8px 10px;
    border: 1px solid #cbd1d8;
    border-radius: 4px;
    background-color: white;
    font-size: 14px;
}

input:focus,
select:focus {
    outline: 2px solid #9bbde0;
    border-color: #3879b9;
}

/* Mensajes */

.status-message {
    min-height: 22px;
    margin-bottom: 8px;
    font-size: 13px;
    color: #68737e;
}

.status-message.error {
    color: #b42318;
}

.status-message.success {
    color: #18794e;
}

/* Tabla */

.table-container {
    width: 100%;
    overflow-x: auto;
}

.products-table {
    width: 100%;
    border-collapse: collapse;
    white-space: nowrap;
}

.products-table th,
.products-table td {
    padding: 12px 10px;
    border-bottom: 1px solid #e7eaee;
    text-align: left;
    font-size: 13px;
}

.products-table th {
    background-color: #f5f7f9;
    color: #45515e;
    font-weight: bold;
}

.products-table tbody tr:hover {
    background-color: #f7f9fb;
}

.products-table .numeric {
    text-align: right;
}

.products-table td.numeric {
    font-variant-numeric: tabular-nums;
}

.empty-row {
    padding: 30px !important;
    text-align: center !important;
    color: #68737e;
}

/* Paginación */

.pagination {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 15px;
    margin-top: 20px;
}

.pagination-info {
    color: #68737e;
    font-size: 13px;
}

.pagination-controls {
    display: flex;
    align-items: center;
    gap: 12px;
    font-size: 13px;
}

button {
    min-height: 36px;
    padding: 7px 14px;
    border: 1px solid #cbd1d8;
    border-radius: 4px;
    background-color: white;
    color: #263747;
    cursor: pointer;
    font-size: 13px;
}

button:hover:not(:disabled) {
    background-color: #edf2f7;
}

button:disabled {
    opacity: 0.45;
    cursor: default;
}

/* Pie */

.main-footer {
    margin-top: 40px;
    padding: 18px 0;
    border-top: 1px solid #dfe3e8;
    color: #68737e;
    font-size: 12px;
}

/* Pantallas pequeñas */

@media (max-width: 650px) {

    .search-toolbar {
        align-items: stretch;
        flex-direction: column;
        gap: 15px;
    }

    .page-size-field {
        width: 100%;
    }

    .pagination {
        align-items: stretch;
        flex-direction: column;
    }

    .pagination-controls {
        justify-content: space-between;
    }

    .products-panel {
        padding: 14px;
    }
}
~~~

## 5. Crear products.js

Archivo: backend/Comercio.Api/wwwroot/js/products.js

Este archivo tendrá toda la lógica de comunicación con la API y actualización de la pantalla.

~~~js
"use strict";

// --------------------------------------------------
// Estado de la pantalla
// --------------------------------------------------

const state = {
    page: 1,
    pageSize: 20,
    totalPages: 0,
    totalItems: 0,
    search: "",
    controller: null
};

// --------------------------------------------------
// Referencias a elementos HTML
// --------------------------------------------------

const searchInput =
    document.getElementById("searchInput");

const pageSizeSelect =
    document.getElementById("pageSize");

const tableBody =
    document.getElementById("productsTableBody");

const statusMessage =
    document.getElementById("statusMessage");

const paginationInfo =
    document.getElementById("paginationInfo");

const currentPage =
    document.getElementById("currentPage");

const previousPageButton =
    document.getElementById("previousPage");

const nextPageButton =
    document.getElementById("nextPage");

// --------------------------------------------------
// Formateadores
// --------------------------------------------------

const currencyFormatter = new Intl.NumberFormat(
    "es-AR",
    {
        style: "currency",
        currency: "ARS"
    }
);

const numberFormatter = new Intl.NumberFormat(
    "es-AR",
    {
        maximumFractionDigits: 3
    }
);

// --------------------------------------------------
// Mensajes
// --------------------------------------------------

function showMessage(message, type = "") {

    statusMessage.textContent = message;

    statusMessage.className = "status-message";

    if (type) {
        statusMessage.classList.add(type);
    }
}

// --------------------------------------------------
// Crear una celda de tabla
// --------------------------------------------------

function createCell(value, className = "") {

    const cell = document.createElement("td");

    cell.textContent = value ?? "";

    if (className) {
        cell.className = className;
    }

    return cell;
}

// --------------------------------------------------
// Mostrar productos
// --------------------------------------------------

function renderProducts(products) {

    tableBody.replaceChildren();

    if (products.length === 0) {

        const row = document.createElement("tr");
        const cell = document.createElement("td");

        cell.colSpan = 5;
        cell.className = "empty-row";
        cell.textContent = "No se encontraron productos.";

        row.appendChild(cell);
        tableBody.appendChild(row);

        return;
    }

    for (const product of products) {

        const row = document.createElement("tr");

        row.appendChild(
            createCell(product.code)
        );

        row.appendChild(
            createCell(product.name)
        );

        row.appendChild(
            createCell(product.barcode || "—")
        );

        row.appendChild(
            createCell(
                currencyFormatter.format(product.salePrice),
                "numeric"
            )
        );

        row.appendChild(
            createCell(
                numberFormatter.format(product.stock),
                "numeric"
            )
        );

        tableBody.appendChild(row);
    }
}

// --------------------------------------------------
// Actualizar controles de paginación
// --------------------------------------------------

function updatePagination() {

    paginationInfo.textContent =
        `${state.totalItems} producto(s) encontrado(s)`;

    currentPage.textContent =
        state.totalPages === 0
            ? "Página 0 de 0"
            : `Página ${state.page} de ${state.totalPages}`;

    previousPageButton.disabled =
        state.page <= 1 || state.totalPages === 0;

    nextPageButton.disabled =
        state.page >= state.totalPages ||
        state.totalPages === 0;
}

// --------------------------------------------------
// Obtener productos desde la API
// --------------------------------------------------

async function loadProducts() {

    // Cancelar una solicitud anterior si todavía
    // se encuentra en ejecución.

    if (state.controller) {
        state.controller.abort();
    }

    const controller = new AbortController();

    state.controller = controller;

    const parameters = new URLSearchParams();

    parameters.set("page", state.page);
    parameters.set("pageSize", state.pageSize);

    if (state.search) {
        parameters.set("q", state.search);
    }

    const url = `/api/products?${parameters.toString()}`;

    showMessage("Consultando productos...");

    try {

        const response = await fetch(url, {
            method: "GET",
            headers: {
                "Accept": "application/json"
            },
            signal: controller.signal
        });

        if (!response.ok) {

            let errorMessage =
                `Error HTTP ${response.status}`;

            try {

                const errorData = await response.json();

                errorMessage =
                    errorData.detail ||
                    errorData.title ||
                    errorMessage;

            } catch {
                // La respuesta no contenía JSON.
            }

            throw new Error(errorMessage);
        }

        const result = await response.json();

        // Ignorar respuestas de solicitudes reemplazadas.

        if (state.controller !== controller) {
            return;
        }

        state.totalItems = result.totalItems;
        state.totalPages = result.totalPages;

        renderProducts(result.items);

        updatePagination();

        showMessage("");

    } catch (error) {

        if (error.name === "AbortError") {
            return;
        }

        console.error("Error al consultar productos:", error);

        tableBody.replaceChildren();

        state.totalItems = 0;
        state.totalPages = 0;

        updatePagination();

        showMessage(
            `No fue posible consultar los productos: ${error.message}`,
            "error"
        );

    } finally {

        if (state.controller === controller) {
            state.controller = null;
        }
    }
}

// --------------------------------------------------
// Búsqueda con demora
// --------------------------------------------------

let searchTimeout = null;

searchInput.addEventListener("input", () => {

    clearTimeout(searchTimeout);

    searchTimeout = setTimeout(() => {

        state.search = searchInput.value.trim();

        state.page = 1;

        loadProducts();

    }, 350);
});

// --------------------------------------------------
// Cambiar tamaño de página
// --------------------------------------------------

pageSizeSelect.addEventListener("change", () => {

    state.pageSize = Number(pageSizeSelect.value);

    state.page = 1;

    loadProducts();
});

// --------------------------------------------------
// Página anterior
// --------------------------------------------------

previousPageButton.addEventListener("click", () => {

    if (state.page > 1) {

        state.page--;

        loadProducts();
    }
});

// --------------------------------------------------
// Página siguiente
// --------------------------------------------------

nextPageButton.addEventListener("click", () => {

    if (state.page < state.totalPages) {

        state.page++;

        loadProducts();
    }
});

// --------------------------------------------------
// Carga inicial
// --------------------------------------------------

loadProducts();
~~~

Hay dos detalles importantes en esta implementación:

* La búsqueda espera 350 milisegundos después de que dejás de escribir antes de consultar la API. Así evitamos generar una solicitud por cada tecla.
* Si una búsqueda nueva comienza mientras otra sigue ejecutándose, cancelamos la anterior. Esto evita que una respuesta antigua reemplace resultados más recientes.

También usamos textContent para mostrar los datos recibidos, en lugar de insertar HTML generado con los valores de la base de datos.

## 6. Ejecutar y probar

Desde la raíz del proyecto:

~~~bash
dotnet build Comercio.sln
~~~

Si la compilación es correcta, iniciá el servidor:

~~~bash
dotnet run --project backend/Comercio.Api
~~~

En la terminal aparecerán las direcciones donde Kestrel está escuchando, por ejemplo:

~~~text
Now listening on: https://localhost:7xxx
Now listening on: http://localhost:5xxx
~~~

Abrí en el navegador la dirección HTTP o HTTPS que indique tu terminal.

Resultado esperado

![Pantalla Proncipal](dribbble.com.jpg "Pantalla Proncipal")

Referencia visual aproximada de la pantalla de listado.

La pantalla deberá mostrar:

* Campo de búsqueda.
* Tabla con los productos recuperados de PostgreSQL.
* Precios y existencias.
* Cantidad total de coincidencias.
* Botones para avanzar y retroceder entre páginas.

Si la pantalla aparece vacía, comprobá primero que la API responda:

~~~bash
curl http://localhost:5080/api/products
~~~

Si utilizás HTTPS, recordá que el puerto puede ser diferente. También podés consultar directamente la raíz:

~~~bash
curl -I http://localhost:5080/
~~~

Deberías recibir una respuesta HTTP satisfactoria.

## 7. Qué tenemos implementado

La arquitectura de comunicación queda así:

<div style="display: flex; flex-direction: column; align-items: center; gap: 12px; max-width: 600px; margin: 20px auto; font-family: Arial, Helvetica, sans-serif;">
    <div style="width: 100%; padding: 18px; box-sizing: border-box; text-align: center; background-color: #eaf2f8; border: 1px solid #b8cddd; border-radius: 6px;">
        <strong style="font-size: 16px;">Navegador</strong>
        <div style=" margin-top: 6px; color: #536575; font-size: 13px;">index.html · site.css · products.js</div>
    </div>
    <div style="font-size: 22px; color: #68737e;">↕</div>
    <div style="width: 100%; padding: 18px; box-sizing: border-box; text-align: center; background-color: #eaf2f8; border: 1px solid #b8cddd; border-radius: 6px;">
        <strong style="font-size: 16px;">ASP.NET Core / Kestrel</strong>
        <div style="margin-top: 6px; color: #536575; font-size: 13px;">GET /api/products</div>
    </div>
    <div style="font-size: 22px; color: #68737e;">↕</div>
    <div style="width: 100%; padding: 18px; box-sizing: border-box; text-align: center; background-color: #eaf2f8; border: 1px solid #b8cddd; border-radius: 6px;">
        <strong style="font-size: 15px;">ProductController → ProductService → ProductRepository</strong>
    </div>
    <div style="font-size: 22px; color: #68737e;">↕</div>
    <div style="width: 100%; padding: 18px; box-sizing: border-box; text-align: center; background-color: #eaf2f8; border: 1px solid #b8cddd; border-radius: 6px;">
        <strong style="font-size: 16px;">PostgreSQL</strong>
        <div style="margin-top: 6px; color: #536575; font-size: 13px;">Tabla products</div>
    </div>
</div>

El frontend no conoce las credenciales de PostgreSQL ni se conecta directamente a la base de datos: todas las operaciones pasan por la API.

Siguiente etapa: incorporar el formulario de alta y modificación de productos, con validaciones, selección de categorías y comunicación mediante POST y PUT. Primero conviene comprobar que esta pantalla de listado funciona correctamente con los datos reales de tu base de datos.

# Incorporar el alta y la modificación

La pantalla tendrá estas funciones:

* Botón Nuevo producto.
* Formulario para cargar o modificar los datos.
* Selección de categoría desde PostgreSQL.
* Validación de campos obligatorios, longitudes y valores numéricos.
* Envío mediante POST /api/products para altas y PUT /api/products/{id} para modificaciones.
* Mensajes de confirmación o error.
* Actualización del listado después de guardar.

Hay un detalle que debemos resolver primero: tenemos implementada la validación de categorías en ProductService, pero todavía no tenemos un endpoint para consultarlas desde el navegador. Por eso agregaremos GET /api/categories, respetando la misma separación Controller → Service → Repository.

## 1. Incorporar la consulta de categorías en el backend

La tabla categories tiene estos campos:

* id
* name
* description
* active

Creá los siguientes archivos.

~~~archivo
Models/Category.cs
~~~

~~~cs
namespace Comercio.Api.Models;

public sealed class Category
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Active { get; set; }
}
~~~

~~~archivo
Repositories/ICategoryRepository.cs
~~~

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Repositories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
~~~

~~~archivo
Repositories/CategoryRepository.cs
~~~

~~~cs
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
~~~

~~~archivo
Services/ICategoryService.cs
~~~

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
~~~

~~~archivo
Services/CategoryService.cs
~~~

~~~cs
using Comercio.Api.Models;
using Comercio.Api.Repositories;

namespace Comercio.Api.Services;

public sealed class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
~~~

~~~archivo
Controllers/CategoriesController.cs
~~~

~~~cs
using Comercio.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(
            cancellationToken);

        return Ok(categories);
    }
}
~~~

En Program.cs, junto a los registros de productos, agregá:

~~~cs
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
~~~

Y verificá que estén estos using:

~~~cs
using Comercio.Api.Repositories;
using Comercio.Api.Services;
~~~

Con esto, GET /api/categories devolverá las categorías activas.

Probalo:

~~~bash
curl "http://localhost:5080/api/categories"
~~~

La respuesta es:

~~~json
[
    {
        "id": 1,
        "name": "Almacén",
        "description": "Productos de almacén",
        "active": true
    },
    {"id":2,"name":"Bebidas","description":"Bebidas con y sin alcohol","active":true},
    {"id":4,"name":"Carnicería","description":"Carnes y derivados","active":true},
    {"id":3,"name":"Lácteos","description":"Leche, quesos y derivados","active":true},
    {"id":6,"name":"Limpieza","description":"Productos de limpieza","active":true},
    {"id":7,"name":"Otros","description":"Productos varios","active":true},
    {"id":5,"name":"Verdulería","description":"Frutas y verduras","active":true}
]
~~~

Los valores son los registros que están en la base de datos.

## 2. Agregar el formulario a index.html

Vamos a mantener el listado que ya funciona y agregar el formulario en la misma página. El formulario estará oculto inicialmente y aparecerá al pulsar Nuevo producto o Modificar.

Reemplazá el contenido de wwwroot/index.html por esta versión:

~~~html
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">

    <meta name="description" content="Sistema de gestión comercial">

    <title>Comercio - Productos</title>

    <link rel="stylesheet" href="/css/site.css">
    <script src="/js/products.js" defer></script>
</head>

<body>

    <header class="main-header">
        <div class="container">
            <h1>Comercio</h1>
            <span class="header-subtitle">Gestión comercial</span>
        </div>
    </header>

    <main class="container">

        <section class="page-heading">
            <div>
                <h2>Productos</h2>
                <p>Consulta, búsqueda y administración de productos.</p>
            </div>

            <button type="button" id="newProductButton">
                Nuevo producto
            </button>
        </section>

        <!-- Formulario de alta y modificación -->

        <section id="productFormPanel"
                 class="products-panel form-panel"
                 hidden>

            <h3 id="formTitle">Nuevo producto</h3>

            <form id="productForm">

                <div class="form-grid">

                    <div class="form-field">
                        <label for="categoryId">Categoría</label>

                        <select id="categoryId" name="categoryId">
                            <option value="">Sin categoría</option>
                        </select>
                    </div>

                    <div class="form-field">
                        <label for="code">Código *</label>

                        <input
                            type="text"
                            id="code"
                            name="code"
                            maxlength="40"
                            required>
                    </div>

                    <div class="form-field">
                        <label for="barcode">Código de barras</label>

                        <input
                            type="text"
                            id="barcode"
                            name="barcode"
                            maxlength="50">
                    </div>

                    <div class="form-field">
                        <label for="name">Nombre *</label>

                        <input
                            type="text"
                            id="name"
                            name="name"
                            maxlength="150"
                            required>
                    </div>

                    <div class="form-field form-field-wide">
                        <label for="description">Descripción</label>

                        <textarea
                            id="description"
                            name="description"
                            maxlength="300"
                            rows="2"></textarea>
                    </div>

                    <div class="form-field">
                        <label for="unit">Unidad *</label>

                        <input
                            type="text"
                            id="unit"
                            name="unit"
                            maxlength="20"
                            value="unidad"
                            required>
                    </div>

                    <div class="form-field">
                        <label for="purchasePrice">Precio de compra</label>

                        <input
                            type="number"
                            id="purchasePrice"
                            name="purchasePrice"
                            min="0"
                            max="9999999999.9999"
                            step="0.0001"
                            value="0"
                            required>
                    </div>

                    <div class="form-field">
                        <label for="salePrice">Precio de venta</label>

                        <input
                            type="number"
                            id="salePrice"
                            name="salePrice"
                            min="0"
                            max="9999999999.9999"
                            step="0.0001"
                            value="0"
                            required>
                    </div>

                    <div class="form-field">
                        <label for="minStock">Existencia mínima</label>

                        <input
                            type="number"
                            id="minStock"
                            name="minStock"
                            min="0"
                            max="99999999999.999"
                            step="0.001"
                            value="0"
                            required>
                    </div>

                </div>

                <p class="form-note">
                    Los campos marcados con * son obligatorios.
                    La existencia actual se administra por separado.
                </p>

                <div id="formMessage"
                     class="status-message"
                     role="alert"
                     aria-live="polite">
                </div>

                <div class="form-actions">

                    <button type="submit" id="saveProductButton">
                        Guardar
                    </button>

                    <button type="button"
                            id="cancelFormButton"
                            class="secondary-button">
                        Cancelar
                    </button>

                </div>

            </form>
        </section>

        <!-- Listado de productos -->

        <section class="products-panel">

            <div class="search-toolbar">

                <div class="search-field">
                    <label for="searchInput">
                        Buscar productos
                    </label>

                    <input
                        type="search"
                        id="searchInput"
                        placeholder="Código, código de barras o nombre..."
                        autocomplete="off">
                </div>

                <div class="page-size-field">
                    <label for="pageSize">Productos por página</label>

                    <select id="pageSize">
                        <option value="10">10</option>
                        <option value="20" selected>20</option>
                        <option value="50">50</option>
                        <option value="100">100</option>
                    </select>
                </div>

            </div>

            <div id="statusMessage"
                 class="status-message"
                 role="status"
                 aria-live="polite">
            </div>

            <div class="table-container">

                <table class="products-table">

                    <thead>
                        <tr>
                            <th>Código</th>
                            <th>Descripción</th>
                            <th>Código de barras</th>
                            <th class="numeric">Precio de venta</th>
                            <th class="numeric">Existencia</th>
                            <th>Acciones</th>
                        </tr>
                    </thead>

                    <tbody id="productsTableBody"></tbody>

                </table>

            </div>

            <div class="pagination">

                <div id="paginationInfo" class="pagination-info"></div>

                <div class="pagination-controls">

                    <button type="button"
                            id="previousPage"
                            disabled>
                        Anterior
                    </button>

                    <span id="currentPage">Página 1</span>

                    <button type="button"
                            id="nextPage"
                            disabled>
                        Siguiente
                    </button>

                </div>

            </div>

        </section>

    </main>

    <footer class="main-footer">
        <div class="container">
            Sistema de gestión comercial
        </div>
    </footer>

</body>
</html>
~~~

## 3. Incorporar los estilos del formulario

Agregá estas reglas al final de wwwroot/css/site.css. No hace falta eliminar los estilos anteriores.

~~~css
/* Encabezado de la página */

.page-heading {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 15px;
}

/* Formulario */

.form-panel {
    margin-bottom: 22px;
}

.form-panel[hidden] {
    display: none;
}

.form-panel h3 {
    margin: 0 0 22px;
    font-size: 19px;
}

.form-grid {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 18px;
}

.form-field {
    min-width: 0;
}

.form-field-wide {
    grid-column: 1 / -1;
}

.form-field label {
    display: block;
    margin-bottom: 7px;
    font-size: 13px;
    font-weight: bold;
}

.form-field input,
.form-field select,
.form-field textarea {
    width: 100%;
    padding: 9px 10px;
    border: 1px solid #cbd1d8;
    border-radius: 4px;
    font-family: inherit;
    font-size: 14px;
}

.form-field input,
.form-field select {
    height: 39px;
}

.form-field textarea {
    resize: vertical;
}

.form-note {
    margin: 18px 0;
    color: #68737e;
    font-size: 12px;
}

.form-actions {
    display: flex;
    gap: 10px;
    margin-top: 12px;
}

.secondary-button {
    background-color: #f5f7f9;
}

.edit-button {
    min-height: 30px;
    padding: 5px 10px;
}

@media (max-width: 650px) {

    .page-heading {
        align-items: flex-start;
        flex-direction: column;
    }

    .form-grid {
        grid-template-columns: 1fr;
    }

    .form-field-wide {
        grid-column: auto;
    }
}
~~~

## 4. Reemplazar products.js

Ahora vamos a integrar la consulta de categorías, la carga de datos para modificar y el envío de los formularios.

Reemplazá el contenido de wwwroot/js/products.js por el siguiente:

~~~js
"use strict";

// --------------------------------------------------
// Estado de la pantalla
// --------------------------------------------------

const state = {
    page: 1,
    pageSize: 20,
    totalPages: 0,
    totalItems: 0,
    search: "",
    controller: null,
    categories: [],
    editingId: null
};

// --------------------------------------------------
// Referencias HTML
// --------------------------------------------------

const searchInput = document.getElementById("searchInput");
const pageSizeSelect = document.getElementById("pageSize");
const tableBody = document.getElementById("productsTableBody");
const statusMessage = document.getElementById("statusMessage");
const paginationInfo = document.getElementById("paginationInfo");
const currentPage = document.getElementById("currentPage");

const previousPageButton = document.getElementById("previousPage");
const nextPageButton = document.getElementById("nextPage");

const newProductButton = document.getElementById("newProductButton");
const productFormPanel = document.getElementById("productFormPanel");
const productForm = document.getElementById("productForm");
const formTitle = document.getElementById("formTitle");
const formMessage = document.getElementById("formMessage");
const saveProductButton = document.getElementById("saveProductButton");
const cancelFormButton = document.getElementById("cancelFormButton");
const categorySelect = document.getElementById("categoryId");

// --------------------------------------------------
// Formateadores
// --------------------------------------------------

const currencyFormatter = new Intl.NumberFormat("es-AR", {
    style: "currency",
    currency: "ARS"
});

const numberFormatter = new Intl.NumberFormat("es-AR", {
    maximumFractionDigits: 3
});

// --------------------------------------------------
// Mensajes
// --------------------------------------------------

function showMessage(element, message, type = "") {

    element.textContent = message;
    element.className = "status-message";

    if (type) {
        element.classList.add(type);
    }
}

// --------------------------------------------------
// Manejo de errores de la API
// --------------------------------------------------

async function getApiError(response) {

    try {

        const data = await response.json();

        if (data.errors) {

            const validationErrors = Object.values(data.errors)
                .flat()
                .join(" ");

            if (validationErrors) {
                return validationErrors;
            }
        }

        return data.detail ||
            data.title ||
            `Error HTTP ${response.status}`;

    } catch {

        return `Error HTTP ${response.status}`;
    }
}

// --------------------------------------------------
// Cargar categorías
// --------------------------------------------------

async function loadCategories() {

    const response = await fetch("/api/categories", {
        headers: {
            "Accept": "application/json"
        }
    });

    if (!response.ok) {
        throw new Error(await getApiError(response));
    }

    state.categories = await response.json();

    categorySelect.replaceChildren();

    const emptyOption = document.createElement("option");

    emptyOption.value = "";
    emptyOption.textContent = "Sin categoría";

    categorySelect.appendChild(emptyOption);

    for (const category of state.categories) {

        const option = document.createElement("option");

        option.value = category.id;
        option.textContent = category.name;

        categorySelect.appendChild(option);
    }
}

// --------------------------------------------------
// Mostrar u ocultar formulario
// --------------------------------------------------

function openProductForm() {

    productFormPanel.hidden = false;

    productFormPanel.scrollIntoView({
        behavior: "smooth",
        block: "start"
    });
}

function closeProductForm() {

    productFormPanel.hidden = true;

    state.editingId = null;

    productForm.reset();

    formTitle.textContent = "Nuevo producto";
    saveProductButton.textContent = "Guardar";

    showMessage(formMessage, "");
}

// --------------------------------------------------
// Nuevo producto
// --------------------------------------------------

function newProduct() {

    state.editingId = null;

    productForm.reset();

    formTitle.textContent = "Nuevo producto";
    saveProductButton.textContent = "Guardar";

    showMessage(formMessage, "");

    openProductForm();

    document.getElementById("code").focus();
}

// --------------------------------------------------
// Obtener un producto para modificar
// --------------------------------------------------

async function editProduct(id) {

    showMessage(statusMessage, "Consultando producto...");

    try {

        const response = await fetch(`/api/products/${id}`, {
            headers: {
                "Accept": "application/json"
            }
        });

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        const product = await response.json();

        state.editingId = product.id;

        document.getElementById("categoryId").value =
            product.categoryId ?? "";

        document.getElementById("code").value =
            product.code;

        document.getElementById("barcode").value =
            product.barcode ?? "";

        document.getElementById("name").value =
            product.name;

        document.getElementById("description").value =
            product.description ?? "";

        document.getElementById("unit").value =
            product.unit;

        document.getElementById("purchasePrice").value =
            product.purchasePrice;

        document.getElementById("salePrice").value =
            product.salePrice;

        document.getElementById("minStock").value =
            product.minStock;

        formTitle.textContent = "Modificar producto";
        saveProductButton.textContent = "Guardar cambios";

        showMessage(formMessage, "");
        showMessage(statusMessage, "");

        openProductForm();

    } catch (error) {

        showMessage(
            statusMessage,
            `No fue posible consultar el producto: ${error.message}`,
            "error"
        );
    }
}

// --------------------------------------------------
// Crear celda de tabla
// --------------------------------------------------

function createCell(value, className = "") {

    const cell = document.createElement("td");

    cell.textContent = value ?? "";

    if (className) {
        cell.className = className;
    }

    return cell;
}

// --------------------------------------------------
// Mostrar productos
// --------------------------------------------------

function renderProducts(products) {

    tableBody.replaceChildren();

    if (products.length === 0) {

        const row = document.createElement("tr");
        const cell = document.createElement("td");

        cell.colSpan = 6;
        cell.className = "empty-row";
        cell.textContent = "No se encontraron productos.";

        row.appendChild(cell);
        tableBody.appendChild(row);

        return;
    }

    for (const product of products) {

        const row = document.createElement("tr");

        row.appendChild(createCell(product.code));
        row.appendChild(createCell(product.name));
        row.appendChild(createCell(product.barcode || "—"));

        row.appendChild(
            createCell(
                currencyFormatter.format(product.salePrice),
                "numeric"
            )
        );

        row.appendChild(
            createCell(
                numberFormatter.format(product.stock),
                "numeric"
            )
        );

        const actionsCell = document.createElement("td");
        const editButton = document.createElement("button");

        editButton.type = "button";
        editButton.className = "edit-button";
        editButton.textContent = "Modificar";
        editButton.dataset.id = product.id;

        actionsCell.appendChild(editButton);
        row.appendChild(actionsCell);

        tableBody.appendChild(row);
    }
}

// --------------------------------------------------
// Paginación
// --------------------------------------------------

function updatePagination() {

    paginationInfo.textContent =
        `${state.totalItems} producto(s) encontrado(s)`;

    currentPage.textContent =
        state.totalPages === 0
            ? "Página 0 de 0"
            : `Página ${state.page} de ${state.totalPages}`;

    previousPageButton.disabled =
        state.page <= 1 || state.totalPages === 0;

    nextPageButton.disabled =
        state.page >= state.totalPages ||
        state.totalPages === 0;
}

// --------------------------------------------------
// Consultar productos
// --------------------------------------------------

async function loadProducts() {

    if (state.controller) {
        state.controller.abort();
    }

    const controller = new AbortController();

    state.controller = controller;

    const parameters = new URLSearchParams();

    parameters.set("page", state.page);
    parameters.set("pageSize", state.pageSize);

    if (state.search) {
        parameters.set("q", state.search);
    }

    try {

        showMessage(statusMessage, "Consultando productos...");

        const response = await fetch(
            `/api/products?${parameters.toString()}`,
            {
                headers: {
                    "Accept": "application/json"
                },
                signal: controller.signal
            }
        );

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        const result = await response.json();

        if (state.controller !== controller) {
            return;
        }

        state.totalItems = result.totalItems;
        state.totalPages = result.totalPages;

        renderProducts(result.items);
        updatePagination();

        showMessage(statusMessage, "");

    } catch (error) {

        if (error.name === "AbortError") {
            return;
        }

        console.error("Error al consultar productos:", error);

        tableBody.replaceChildren();

        state.totalItems = 0;
        state.totalPages = 0;

        updatePagination();

        showMessage(
            statusMessage,
            `No fue posible consultar los productos: ${error.message}`,
            "error"
        );

    } finally {

        if (state.controller === controller) {
            state.controller = null;
        }
    }
}

// --------------------------------------------------
// Preparar datos del formulario
// --------------------------------------------------

function getProductFormData() {

    const categoryValue = categorySelect.value;

    return {
        categoryId: categoryValue === ""
            ? null
            : Number(categoryValue),

        code: document.getElementById("code").value.trim(),

        barcode: document.getElementById("barcode").value.trim() || null,

        name: document.getElementById("name").value.trim(),

        description:
            document.getElementById("description").value.trim() || null,

        unit: document.getElementById("unit").value.trim(),

        purchasePrice: Number(
            document.getElementById("purchasePrice").value
        ),

        salePrice: Number(
            document.getElementById("salePrice").value
        ),

        minStock: Number(
            document.getElementById("minStock").value
        )
    };
}

// --------------------------------------------------
// Guardar producto: POST o PUT
// --------------------------------------------------

async function saveProduct(event) {

    event.preventDefault();

    if (!productForm.reportValidity()) {
        return;
    }

    const isEditing = state.editingId !== null;

    const url = isEditing
        ? `/api/products/${state.editingId}`
        : "/api/products";

    const method = isEditing ? "PUT" : "POST";

    const data = getProductFormData();

    saveProductButton.disabled = true;

    showMessage(formMessage, "Guardando producto...");

    try {

        const response = await fetch(url, {
            method,
            headers: {
                "Content-Type": "application/json",
                "Accept": "application/json"
            },
            body: JSON.stringify(data)
        });

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        closeProductForm();

        state.page = 1;

        await loadProducts();

        showMessage(
            statusMessage,
            isEditing
                ? "Producto modificado correctamente."
                : "Producto creado correctamente.",
            "success"
        );

    } catch (error) {

        console.error("Error al guardar producto:", error);

        showMessage(
            formMessage,
            `No fue posible guardar el producto: ${error.message}`,
            "error"
        );

    } finally {

        saveProductButton.disabled = false;
    }
}

// --------------------------------------------------
// Eventos
// --------------------------------------------------

let searchTimeout = null;

searchInput.addEventListener("input", () => {

    clearTimeout(searchTimeout);

    searchTimeout = setTimeout(() => {

        state.search = searchInput.value.trim();
        state.page = 1;

        loadProducts();

    }, 350);
});

pageSizeSelect.addEventListener("change", () => {

    state.pageSize = Number(pageSizeSelect.value);
    state.page = 1;

    loadProducts();
});

previousPageButton.addEventListener("click", () => {

    if (state.page > 1) {
        state.page--;
        loadProducts();
    }
});

nextPageButton.addEventListener("click", () => {

    if (state.page < state.totalPages) {
        state.page++;
        loadProducts();
    }
});

newProductButton.addEventListener("click", newProduct);

cancelFormButton.addEventListener("click", closeProductForm);

productForm.addEventListener("submit", saveProduct);

tableBody.addEventListener("click", event => {

    const button = event.target.closest("button[data-id]");

    if (!button) {
        return;
    }

    editProduct(button.dataset.id);
});

// --------------------------------------------------
// Inicialización
// --------------------------------------------------

async function initialize() {

    try {

        await loadCategories();

        await loadProducts();

    } catch (error) {

        console.error("Error al inicializar la pantalla:", error);

        showMessage(
            statusMessage,
            `No fue posible inicializar la pantalla: ${error.message}`,
            "error"
        );
    }
}

initialize();
~~~

## 5. Compilar y probar

Desde el directorio raíz del proyecto:

~~~bash
dotnet clean Comercio.sln
dotnet build Comercio.sln
~~~

Si la compilación es correcta, iniciá la aplicación:

~~~bash
dotnet run --project backend/Comercio.Api
~~~

Abrí la dirección que indique Kestrel en el navegador.

Pruebas que debemos realizar

Alta Crear un producto

1. Pulsá Nuevo producto.
2. Seleccioná una categoría.
3. Ingresá código, nombre, unidad y precios.
4. Pulsá Guardar.

El navegador enviará una solicitud:

~~~html
POST /api/products
Content-Type: application/json
~~~

Con un contenido similar a:

~~~json
{
  "categoryId": 3,
  "code": "PROD001",
  "barcode": "7790001234567",
  "name": "Leche entera",
  "description": "Leche entera larga vida",
  "unit": "litro",
  "purchasePrice": 1100.00,
  "salePrice": 1500.00,
  "minStock": 10.000
}
~~~

Modificación Modificar un producto

1. Buscá un producto en el listado.
2. Pulsá Modificar en su fila.
3. Cambiá alguno de sus datos.
4. Pulsá Guardar cambios.

El navegador primero consultará el producto:

~~~html
GET /api/products/15
~~~

Y después enviará:

~~~html
PUT /api/products/15
Content-Type: application/json
~~~

El contenido JSON tendrá los mismos campos que el ejemplo anterior.

Validaciones implementadas

| Campo             | Validación                         |
|-------------------|------------------------------------|
| Código            | Obligatorio, máximo 40 caracteres  |
| Nombre            | Obligatorio, máximo 150 caracteres |
| Código de barras  | Opcional, máximo 50 caracteres     |
| Descripción       | Opcional, máximo 300 caracteres    |
| Unidad            | Obligatoria, máximo 20 caracteres  |
| Precio de compra  | Mayor o igual a cero               |
| Precio de venta   | Mayor o igual a cero               |
| Existencia mínima | Mayor o igual a cero               |
| Categoría         | Debe existir y estar activa        |

También se conservan las validaciones del backend: códigos duplicados, códigos de barras duplicados y categorías inexistentes.

Una decisión importante sobre el stock: no incluimos la existencia actual en el formulario. La modificación directa del stock puede alterar el inventario sin dejar constancia de por qué ocurrió. Más adelante implementaremos un módulo de movimientos de inventario para registrar entradas, salidas y ajustes.

## 6. Estado de la aplicación

Con esta incorporación ya tenemos:

* Listado de productos.
* Búsqueda por código, código de barras y nombre.
* Paginación.
* Consulta de categorías.
* Alta de productos.
* Modificación de productos.
* Validaciones en frontend y backend.

La siguiente etapa será incorporar la baja lógica de productos mediante DELETE /api/products/{id}, con una confirmación antes de ejecutarla. Después podremos completar la administración de categorías y comenzar a trabajar en los movimientos de stock.

# ¿Cómo agregar a la table class="products-table" la posibilidad que el usuario ordene la tabla mediante una columna que elija utilizando un control a la derecha del encabezado de la tabla, que sea un botón que pueda alternarse entre "ascendente", "descandente" o "desordenado"?

...

# La solución anterior, no es lo necesario, la forma que el usuario debe elegir el ordenamiento de la tabla completa, es cliqueando un botón triestado, que alterne entre desordenado, ascendente, descendente, desordenado y así sucesivamente, que se encuentre, a la derecha, del encabezado de cada columna, la tabla debe ordenarse en forma completa y luego ser paginada, es decir, debe hacerse por backend. La tabla puede contener columnas que no admitan ordenamiento, por lo tanto, en esas columnas no aparecerá el botón triestado.

El ordenamiento debe realizarse íntegramente en PostgreSQL, antes de aplicar LIMIT y OFFSET. De ese modo, la paginación siempre representa una porción de la tabla ya ordenada, independientemente de cuántos productos existan.

La solución tendrá estas características:

Cada columna que admita ordenamiento tendrá su propio botón triestado a la derecha del título.

Las columnas no ordenables no tendrán botón.

Al pulsar un botón, sus estados serán: desordenado → ascendente → descendente → desordenado.

Solo una columna podrá estar ordenada a la vez.

Al elegir otra columna, comenzará en ascendente y se desactivará el ordenamiento anterior.

El backend recibirá la columna y la dirección, construirá el ORDER BY y después aplicará la paginación.

Vamos a modificar el módulo que ya tenemos, conservando la búsqueda y la paginación actuales.

## 1. Backend: ampliar ProductSearchRequest

En Models/Requests/ProductSearchRequest.cs, agregá dos propiedades:

~~~cs
public string? SortBy { get; set; }

public string SortDirection { get; set; } = "none";
~~~

La clase completa quedaría:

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

    public string? SortBy { get; set; }

    public string SortDirection { get; set; } = "none";
}
~~~

Los nombres de las propiedades serán los que utilice también JavaScript al construir la solicitud HTTP.

## 2. Backend: validar las columnas y la dirección

En ProductService.cs, dentro del método SearchAsync, agregaremos la validación del ordenamiento.

Las columnas que inicialmente permitiremos ordenar serán:

| Valor de SortBy | Columna PostgreSQL |
|-----------------|--------------------|
| code            | code               |
| name            | name               |
| barcode         | barcode            |
| salePrice       | sale_price         |
| stock           | stock              |

Podés incorporar esta validación al servicio:

~~~cs
private static readonly HashSet<string> AllowedSortColumns =
[
    "code",
    "name",
    "barcode",
    "salePrice",
    "stock"
];
~~~

Y en SearchAsync, antes de llamar al repositorio:

~~~cs
var sortDirection = request.SortDirection.Trim().ToLowerInvariant();

if (sortDirection is not ("none" or "asc" or "desc"))
{
    throw new ArgumentException(
        "La dirección de ordenamiento no es válida.");
}

if (sortDirection != "none")
{
    if (string.IsNullOrWhiteSpace(request.SortBy) ||
        !AllowedSortColumns.Contains(request.SortBy))
    {
        throw new ArgumentException(
            "La columna de ordenamiento no es válida.");
    }
}
else
{
    request.SortBy = null;
}
~~~

Esto evita que el cliente pueda introducir nombres arbitrarios de columnas o fragmentos SQL.

## 3. Backend: modificar el repositorio

Tenemos que transmitir los dos nuevos valores desde el servicio hasta ProductRepository.

### A. Modificar IProductRepository.cs

La firma actual de SearchAsync debe incorporar sortBy y sortDirection:

~~~cs
Task<(IReadOnlyList<Product> Items, long TotalItems)> SearchAsync(
    string? search,
    long? categoryId,
    int pageSize,
    long offset,
    string? sortBy,
    string sortDirection,
    CancellationToken cancellationToken = default);
~~~

### B. Modificar ProductService.cs

En la llamada al repositorio, agregá los nuevos argumentos:

~~~cs
var result = await _productRepository.SearchAsync(
    search,
    request.CategoryId,
    request.PageSize,
    offset,
    request.SortBy,
    sortDirection,
    cancellationToken);
~~~

Usá los nombres de variables que ya tengas en tu método; lo importante es pasar ambos valores.

### C. Modificar ProductRepository.cs

La clave es construir el ORDER BY mediante una lista cerrada de columnas permitidas. Nunca debemos insertar directamente SortBy recibido desde HTTP en una consulta SQL.

Podés agregar este método privado:

~~~cs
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
~~~

Observá que agregué id ASC como segundo criterio. Esto es importante: si varios productos tienen el mismo precio, por ejemplo, el orden entre ellos será estable y no cambiará arbitrariamente entre páginas.

Ahora, dentro de SearchAsync, donde actualmente tenés la consulta SELECT con:

~~~sql
ORDER BY name
LIMIT @pageSize
OFFSET @offset
~~~

reemplazá esa parte por una consulta construida de esta manera:

~~~cs
string orderBy = GetOrderBy(sortBy, sortDirection);

string sql = $"""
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
    -- Aquí se conservan los filtros actuales de búsqueda.
    ORDER BY {orderBy}
    LIMIT @pageSize
    OFFSET @offset;
    """;
~~~

Importante: conservá las condiciones WHERE y los parámetros que ya tenés implementados en tu SearchAsync. El fragmento muestra el lugar donde debe insertarse el ordenamiento; no reemplaza los filtros actuales.

El resultado será:

PostgreSQL aplica los filtros.

PostgreSQL ordena todos los registros que coinciden.

PostgreSQL aplica LIMIT y OFFSET.

El backend devuelve la página solicitada.

El COUNT que ya tenés implementado no necesita modificaciones.

### D. Controlar los errores de validación en el controlador

Como el servicio puede lanzar ArgumentException, el GET de ProductsController.cs debe responder con HTTP 400 y no con HTTP 500.

Adaptá la acción GetAll (o el nombre que tenga actualmente tu acción de búsqueda):

~~~cs
[HttpGet]
public async Task<IActionResult> GetAll(
    [FromQuery] ProductSearchRequest request,
    CancellationToken cancellationToken)
{
    try
    {
        var result = await _productService.SearchAsync(
            request,
            cancellationToken);

        return Ok(result);
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}
~~~

Esto presupone que la firma de tu servicio recibe ProductSearchRequest y CancellationToken, como en la implementación actual.

## 4. Frontend: botones en los encabezados

En index.html, modificá el encabezado de la tabla. Para cada columna ordenable agregamos un botón con data-sort.

~~~html
<thead>
    <tr>
        <th>
            <div class="th-content">
                Código
                <button type="button"
                        class="sort-button"
                        data-sort="code"
                        aria-label="Ordenar por código">
                    ↕
                </button>
            </div>
        </th>

        <th>
            <div class="th-content">
                Descripción
                <button type="button"
                        class="sort-button"
                        data-sort="name"
                        aria-label="Ordenar por descripción">
                    ↕
                </button>
            </div>
        </th>

        <th>
            <div class="th-content">
                Código de barras
                <button type="button"
                        class="sort-button"
                        data-sort="barcode"
                        aria-label="Ordenar por código de barras">
                    ↕
                </button>
            </div>
        </th>

        <th>
            <div class="th-content">
                Precio venta
                <button type="button"
                        class="sort-button"
                        data-sort="salePrice"
                        aria-label="Ordenar por precio de venta">
                    ↕
                </button>
            </div>
        </th>

        <th>
            <div class="th-content">
                Existencia
                <button type="button"
                        class="sort-button"
                        data-sort="stock"
                        aria-label="Ordenar por existencia">
                    ↕
                </button>
            </div>
        </th>

        <th>Acciones</th>
    </tr>
</thead>
~~~

La columna «Acciones» no tiene botón porque no admite ordenamiento.

## 5. CSS de los botones

Agregá a site.css:

~~~css
.th-content {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 8px;
}

.sort-button {
    display: inline-flex;
    align-items: center;
    justify-content: center;

    width: 25px;
    height: 25px;
    padding: 0;

    border: 1px solid transparent;
    border-radius: 4px;
    background: transparent;

    font-size: 17px;
    cursor: pointer;
}

.sort-button:hover {
    background: #e8e8e8;
}

.sort-button.active {
    border-color: #aaa;
    background: #e8e8e8;
    font-weight: bold;
}
~~~

## 6. JavaScript: controlar los tres estados

### A. Estado de la aplicación

En el objeto state de products.js, agregá:

~~~js
sortBy: null,
sortDirection: "none"
~~~

No necesitamos almacenar los productos ordenados en JavaScript: el orden lo determina PostgreSQL.

### B. Actualizar la apariencia de los botones

Agregá:

~~~js
function updateSortButtons() {
    document.querySelectorAll(".sort-button").forEach(button => {
        const column = button.dataset.sort;

        const active = state.sortBy === column &&
                       state.sortDirection !== "none";

        button.classList.toggle("active", active);

        if (!active) {
            button.textContent = "↕";
            button.setAttribute("aria-label",
                `Ordenar por ${column}`);
            return;
        }

        if (state.sortDirection === "asc") {
            button.textContent = "↑";
            button.setAttribute("aria-label",
                `Orden ascendente por ${column}`);
        } else {
            button.textContent = "↓";
            button.setAttribute("aria-label",
                `Orden descendente por ${column}`);
        }
    });
}
~~~

### C. Asociar los eventos a los botones

Agregá:

~~~js
document.querySelectorAll(".sort-button").forEach(button => {
    button.addEventListener("click", () => {
        const column = button.dataset.sort;

        if (state.sortBy !== column) {
            // Nueva columna: comienza ascendente.
            state.sortBy = column;
            state.sortDirection = "asc";
        } else {
            // Misma columna: alterna los tres estados.
            const directions = {
                none: "asc",
                asc: "desc",
                desc: "none"
            };

            state.sortDirection =
                directions[state.sortDirection];

            if (state.sortDirection === "none") {
                state.sortBy = null;
            }
        }

        // Volvemos a la primera página.
        state.page = 1;

        updateSortButtons();
        loadProducts();
    });
});
~~~

### D. Modificar loadProducts()

En la función loadProducts() ya existente, donde construís los parámetros de la consulta, agregá:

~~~js
if (state.sortBy !== null) {
    params.set("sortBy", state.sortBy);
}

params.set("sortDirection", state.sortDirection);
~~~

Por ejemplo, si actualmente utilizás URLSearchParams:

~~~js
const params = new URLSearchParams({
    q: state.search,
    page: state.page,
    pageSize: state.pageSize,
    sortDirection: state.sortDirection
});

if (state.sortBy !== null) {
    params.set("sortBy", state.sortBy);
}
~~~

Conservá los demás parámetros que ya utiliza tu implementación.

Al cambiar de página, el ordenamiento se mantiene porque state.sortBy y state.sortDirection no se modifican.

## 7. Comportamiento esperado

Ejemplo visual de los encabezados

| Código        | Descripción   | Precio        |
|---------------|---------------|---------------|
| Código      ↕ | Descripción ↑ | Precio      ↕ |
| Sin ordenar   | Ascendente    | Sin ordenar   |

Representación ilustrativa: solamente una columna puede tener un ordenamiento activo.

La secuencia al pulsar repetidamente el botón de una misma columna será:

| Pulsación | Estado      | Indicador |
|-----------|-------------|-----------|
| Inicial   | Desordenado | ↕         |
| Primera   | Ascendente  | ↑         |
| Segunda   | Descendente | ↓         |
| Tercera   | Desordenado | ↕         |
| Cuarta    | Ascendente  | ↑         |

Una decisión de diseño: cuando el estado sea desordenado, mantendría el orden predeterminado que ya utiliza tu consulta (name ASC, id ASC). Así la presentación sigue siendo estable y reproducible, aunque no haya una columna elegida por el usuario.

Con esta implementación, el ordenamiento es global, se ejecuta en PostgreSQL y precede a la paginación.

# ¿Cómo el usuario puede elimina lógicamente un producto?

En la aplicación que estamos desarrollando, la eliminación lógica de un producto se realiza mediante una solicitud HTTP DELETE, que cambia el valor de la columna active de TRUE a FALSE, sin borrar físicamente el registro de PostgreSQL.

Ya tenemos implementada esta funcionalidad en el backend. Nos falta incorporar la acción correspondiente en la interfaz.

## 1. Backend: funcionamiento existente

En ProductRepository.cs, el método DeactivateAsync debe ejecutar:

~~~cs
const string sql = """
    UPDATE products
    SET active = FALSE
    WHERE id = @id
      AND active = TRUE;
    """;
~~~

El método devuelve true si modificó un registro y false si no encontró un producto activo.

En ProductsController.cs, la acción DELETE ya debería estar implementada:

~~~cs
[HttpDelete("{id:long}")]
public async Task<IActionResult> Delete(
    long id,
    CancellationToken cancellationToken)
{
    var result = await _productService.DeactivateAsync(
        id,
        cancellationToken);

    return result ? NoContent() : NotFound();
}
~~~

## 2. Frontend: agregar el botón Eliminar

En products.js, buscá la función renderProducts() que construye las filas de la tabla.

Actualmente tenés un botón para modificar. Agregaremos otro para eliminar.

Dentro de la creación de cada fila, incorporá:

~~~js
const deleteButton = document.createElement("button");

deleteButton.type = "button";
deleteButton.textContent = "Eliminar";
deleteButton.className = "delete-button";
deleteButton.dataset.id = product.id;

deleteButton.addEventListener("click", () => {
    deleteProduct(product.id, product.name);
});

actionsCell.appendChild(deleteButton);

actionsCell representa la celda donde actualmente colocás el botón Modificar. Si utilizás otro nombre de variable, conservá el que ya tenés.
~~~

## 3. Implementar deleteProduct()

Agregá esta función en products.js:

~~~js
async function deleteProduct(id, name) {
    const confirmed = confirm(
        `¿Deseás eliminar el producto "${name}"?`
    );

    if (!confirmed) {
        return;
    }

    try {
        const response = await fetch(`/api/products/${id}`, {
            method: "DELETE"
        });

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        // Si la página quedó vacía, retrocedemos una página.
        if (state.items.length === 1 && state.page > 1) {
            state.page--;
        }

        await loadProducts();

        showStatusMessage(
            "Producto eliminado correctamente.",
            "success"
        );

    } catch (error) {
        showStatusMessage(
            `No fue posible eliminar el producto: ${error.message}`,
            "error"
        );
    }
}
~~~

En este ejemplo, showStatusMessage() representa la función de mensajes de tu interfaz. Si actualmente utilizás otra función para mostrar errores y confirmaciones, conservá esa implementación.

## 4. CSS

Agregá a site.css:

~~~css
.delete-button {
    padding: 5px 10px;
    border: 1px solid #dc3545;
    border-radius: 4px;
    background: white;
    color: #dc3545;
    cursor: pointer;
}

.delete-button:hover {
    background: #dc3545;
    color: white;
}
~~~

## 5. ¿Qué sucede en PostgreSQL?

Supongamos que tenemos este producto:

| id | code   | name         | active |
|----|--------|--------------|--------|
| 15 | LEC001 | Leche entera | TRUE   |

Cuando el usuario confirma la eliminación, el backend ejecuta:

~~~sql
UPDATE products
SET active = FALSE
WHERE id = 15;
~~~

El registro queda así:

| id | code   | name         | active |
|----|--------|--------------|--------|
| 15 | LEC001 | Leche entera | FALSE  |

El producto desaparece del listado porque nuestras consultas utilizan:

WHERE active = TRUE

Pero el registro continúa existiendo en la base de datos.

Importante: esta eliminación no debe permitir borrar productos que tengan movimientos de stock, compras o ventas asociados sin antes considerar las reglas de integridad y conservación de esos registros. La baja lógica permite conservar el historial.

También conviene que más adelante incorporemos una pantalla de productos inactivos y una operación para reactivarlos, sin perder su historial.

# ¿Cómo implementar que la aplicación actualice la tabla de productos luego que el usuario realice alguna acción?

Para nuestra aplicación, conviene implementar un mecanismo centralizado de actualización del listado de productos. Así, cada vez que se realice una operación que pueda modificar los productos, se actualiza la tabla sin duplicar código en cada operación.

Hay dos situaciones que debemos contemplar:

Acciones realizadas en la interfaz actual: crear, modificar, eliminar, cambiar filtros u ordenamiento.

Cambios realizados desde otro lugar: otra ventana del navegador, otro usuario o un proceso externo que modifique PostgreSQL.

Primero implementaremos la primera situación. Después podemos incorporar actualización automática periódica o notificaciones en tiempo real.

## 1. Centralizar la actualización de productos

En products.js, agregá esta función:

~~~cs
async function refreshProducts(options = {}) {
    const {
        resetPage = false,
        showLoading = false
    } = options;

    if (resetPage) {
        state.page = 1;
    }

    if (showLoading) {
        showStatusMessage("Actualizando productos...", "info");
    }

    await loadProducts();
}
~~~

Esta función será el punto de entrada para actualizar la tabla.

## 2. Modificar las operaciones existentes

En lugar de invocar directamente loadProducts() después de cada operación, utilizaremos refreshProducts().

Crear producto

Después de guardar correctamente:

~~~cs
await refreshProducts({
    resetPage: true
});
~~~

Modificar producto

Después de guardar correctamente:

~~~cs
await refreshProducts();
~~~

Eliminar producto

Después de eliminar correctamente:

~~~cs
await refreshProducts();
~~~

En el caso de eliminar, conservá la comprobación que retrocede una página cuando se elimina el último elemento de la página actual.

Cambiar el ordenamiento

Después de actualizar state.sortBy y state.sortDirection:

~~~cs
await refreshProducts({
    resetPage: true
});
~~~

Cambiar los filtros de búsqueda

Cuando el usuario modifica la búsqueda o la categoría:

~~~cs
await refreshProducts({
    resetPage: true
});
~~~

Cambiar de página

Cuando el usuario pulsa Anterior o Siguiente:

~~~cs
await refreshProducts();
~~~

## 3. Evitar solicitudes simultáneas

Tu implementación actual ya utiliza AbortController en loadProducts(). Es una buena decisión porque permite cancelar una consulta anterior cuando el usuario inicia otra.

Asegurate de que loadProducts() tenga una estructura equivalente a esta:

~~~cs
async function loadProducts() {
    if (state.controller) {
        state.controller.abort();
    }

    const controller = new AbortController();
    state.controller = controller;

    try {
        const params = new URLSearchParams({
            page: state.page,
            pageSize: state.pageSize,
            sortDirection: state.sortDirection
        });

        if (state.search) {
            params.set("q", state.search);
        }

        if (state.sortBy) {
            params.set("sortBy", state.sortBy);
        }

        const response = await fetch(
            `/api/products?${params.toString()}`,
            { signal: controller.signal }
        );

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        const data = await response.json();

        state.items = data.items;
        state.totalItems = data.totalItems;
        state.totalPages = data.totalPages;

        renderProducts(data.items);
        renderPagination();

    } catch (error) {
        if (error.name === "AbortError") {
            return;
        }

        showStatusMessage(
            `No fue posible consultar los productos: ${error.message}`,
            "error"
        );

    } finally {
        if (state.controller === controller) {
            state.controller = null;
        }
    }
}
~~~

Este código es una referencia de integración: conservá los nombres y las funciones auxiliares que ya tengas en tu archivo.

## 4. Actualización automática ante cambios externos

Si también queremos que la tabla se actualice cuando otro usuario o proceso modifica la base de datos, podemos incorporar una consulta periódica.

Por ejemplo, cada 30 segundos:

~~~cs
setInterval(() => {
    refreshProducts();
}, 30000);
~~~

Esto permite detectar cambios externos sin necesidad de recargar toda la página.

Sin embargo, tiene dos limitaciones:

El cambio no se refleja inmediatamente, sino en la siguiente consulta.

Si el usuario está editando un producto, una actualización automática podría interferir con su trabajo.

Por eso, en una aplicación comercial más completa, recomendaría implementar posteriormente SignalR o notificaciones de PostgreSQL mediante un mecanismo de notificación del backend.

## 5. Arquitectura recomendada

<div style="border: 1px solid #ccc; border-radius: 8px; padding: 16px; margin: 12px 0;">
  <div style="background-color: #f0f0f0; border-radius: 6px; padding: 14px; text-align: center;">
    <strong>Acción del usuario</strong>
    <div style="font-size: 13px; margin-top: 5px; color: #666;">Crear · Modificar · Eliminar · Buscar · Ordenar</div>
  </div>
  <div style="text-align: center; padding: 8px;">↓</div>
  <div style="border: 1px solid #ccc; border-radius: 6px; padding: 14px; text-align: center;">
    <strong>refreshProducts()</strong>
    <div style="font-size: 13px; margin-top: 5px; color: #666;">Centraliza la actualización</div>
  </div>
  <div style="text-align: center; padding: 8px;">↓</div>
  <div style="border: 1px solid #ccc; border-radius: 6px; padding: 14px; text-align: center;">
    <strong>loadProducts()</strong>
    <div style="font-size: 13px; margin-top: 5px; color: #666;">Solicita los datos al backend</div>
  </div>
  <div style="text-align: center; padding: 8px;">↓</div>
  <div style="background-color: #f0f0f0; border-radius: 6px; padding: 14px; text-align: center;">
    <strong>GET /api/products</strong>
    <div style="font-size: 13px; margin-top: 5px; color: #666;">Filtros · Ordenamiento · Paginación</div>
  </div>
  <div style="text-align: center; padding: 8px;">↓</div>
  <div style="border: 1px solid #ccc; border-radius: 6px; padding: 14px; text-align: center;">
    <strong>PostgreSQL</strong>
    <div style="font-size: 13px; margin-top: 5px; color: #666;">Consulta y devuelve la página ordenada</div>
  </div>
  <div style="text-align: center; padding: 8px;">↓</div>
  <div style="background-color: #f0f0f0; border-radius: 6px; padding: 14px; text-align: center;">
    <strong>renderProducts()</strong>
    <div style="font-size: 13px; margin-top: 5px; color: #666;">Actualiza la tabla en el navegador</div>
  </div>
</div>

Mi recomendación: mantengamos refreshProducts() como función centralizada y loadProducts() como responsable exclusivo de consultar y representar los datos. Así tendremos una separación clara entre las acciones de la interfaz y la actualización del listado.

Más adelante podemos extender este mecanismo para que también se actualicen automáticamente las tablas de categorías, clientes, proveedores y demás módulos de la aplicación.

# Cambiar la barra negra inicial, donde lice "Comercio Gestión comercial", para reemplazar "Comercio" por el nombre de fantasía del comercio

Podemos hacerlo directamente en wwwroot/index.html, reemplazando el texto fijo «Comercio» por el nombre de fantasía del establecimiento.

## 1. Modificar index.html

Buscá el encabezado de la barra negra. Probablemente tengas algo similar a:

~~~html
    <header class="main-header">
        <div class="container">
            <h1>Comercio</h1>
            <span class="header-subtitle">Gestión comercial</span>
        </div>
    </header>
~~~

Reemplazá Comercio por el nombre de fantasía. Por ejemplo:

~~~html
    <header class="main-header">
        <div class="container">
            <h1>Mercado María Luz</h1>
            <span class="header-subtitle">Gestión comercial</span>
        </div>
    </header>
~~~~

## 2. Si querés centralizar el nombre

Mi recomendación es evitar que el nombre del comercio quede repetido en distintos archivos HTML.

Podemos definirlo en un único archivo de configuración JavaScript:

wwwroot/js/config.js

~~~js
const appConfig = {
    businessName: "Mercado María Luz",
    applicationName: "Gestión comercial"
};
~~~

Y en index.html:

~~~html
    <header class="main-header">
        <div class="container">
            <h1 id="businessName"></h1>
            <span id="applicationName" class="header-subtitle"></span>
        </div>
    </header>
~~~~

Antes de cerrar \<\/body\>, cargá los archivos en este orden:

<script src="/js/config.js"></script>
<script src="/js/products.js"></script>

Finalmente, en products.js, durante la inicialización:

~~~js
document.getElementById("businessName").textContent =
    appConfig.businessName;

document.getElementById("applicationName").textContent =
    appConfig.applicationName;
~~~

Así, cuando quieras cambiar el nombre de fantasía, solamente tendrás que modificar config.js.

Mi recomendación: utilizar la segunda alternativa. Más adelante podremos ampliar appConfig con otros datos generales del comercio, como CUIT, domicilio comercial y condición frente al IVA, manteniendo separada la configuración de la lógica de los módulos.

# Facturación

Podemos reutilizar buena parte de la arquitectura que ya implementamos en el ABM de Productos: controladores, servicios, repositorios, validaciones, acceso a PostgreSQL y actualización del frontend.

Sin embargo, antes de comenzar a emitir facturas, recomiendo desarrollar el módulo por etapas.

## 1. Arquitectura del módulo de facturación

Propongo esta estructura:

~~~text
Comercio.Api/
├── Controllers/
│   ├── ProductsController.cs
│   ├── CategoriesController.cs
│   └── InvoicesController.cs
│
├── Models/
│   ├── Product.cs
│   ├── Invoice.cs
│   ├── InvoiceItem.cs
│   └── ...
│
├── Repositories/
│   ├── ProductRepository.cs
│   ├── InvoiceRepository.cs
│   └── ...
│
├── Services/
│   ├── ProductService.cs
│   ├── InvoiceService.cs
│   └── ...
│
└── wwwroot/
    ├── index.html
    ├── js/
    │   ├── products.js
    │   └── invoices.js
    └── css/
        └── site.css
~~~

## 2. Etapas de desarrollo

Propongo el siguiente orden:

1. **Diseño de la base de datos**. Crear las tablas invoices e invoice_items, sus relaciones, restricciones e índices.
2. **Backend de facturación**. Implementar Invoice, InvoiceItem, InvoiceRepository, InvoiceService e InvoicesController.
3. **Interfaz de facturación**. Crear la pantalla para seleccionar productos, cantidades, precios, descuentos y calcular los importes.
4. **Registro de facturas**. Guardar la factura y sus ítems en una única transacción PostgreSQL, garantizando la consistencia de los datos y del stock.
5. **Facturación electrónica ARCA**. Incorporar la integración con los servicios web de ARCA, inicialmente en ambiente de homologación, para obtener el CAE.
6. **Consulta e impresión**. Consultar facturas emitidas, visualizar sus detalles e imprimir los comprobantes.

## 3. Algunas decisiones importantes antes de programar

Hay cuestiones que conviene definir desde el principio:

* Tipos de comprobantes: factura A, B, C, notas de crédito y débito.
* Numeración correlativa por punto de venta y tipo de comprobante.
* Alícuotas de IVA y condición fiscal del comercio.
* Tratamiento de precios con impuestos incluidos.
* Descuentos por producto y sobre el total.
* Actualización del stock y registro de movimientos.
* Conservación de los datos históricos de productos y precios en cada factura.

Especialmente importante: una factura emitida debe conservar la descripción, cantidad, precio e impuestos de cada producto tal como estaban al momento de la operación. No debe depender de los valores actuales de la tabla products.

## 4. Mi recomendación para comenzar

Empezaría por el diseño de la base de datos de facturación, antes de escribir los controladores o la interfaz.

Así evitamos tener que modificar posteriormente la estructura cuando incorporemos ARCA.

Una primera estructura sería:

* invoices: encabezado de la factura.
* invoice_items: detalle de los productos facturados.
* invoice_payments: medios de pago e importes recibidos.
* stock_movements: movimientos de existencias asociados a las operaciones.

Podemos avanzar con el diseño SQL completo de estas tablas, sus relaciones, restricciones y criterios de integridad, compatible con PostgreSQL 17.12.
