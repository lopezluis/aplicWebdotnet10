# Agregado VatRate y VatCategory al ABM de Producto

¿Cómo agrego en base de datos las restricciones CHECK para admitir solamente las tasas y categorías fiscales válidas? ¿Cómo modifico los códigos C#, ProductWriteRequest, ProductService y ProductRepository para que el ABM de Productos, permita consultar y modificar los valores VatRate y VatCategory y sus respectivos campos en base de datos?

Para incorporar el IVA al ABM de Productos hay que modificar cuatro componentes de C#: Product, ProductWriteRequest, ProductService y ProductRepository. También hay que modificar las consultas SQL y, finalmente, agregar los controles correspondientes al formulario de productos.

Revisé el ProductRepository.cs que habías compartido. La implementación utiliza consultas SQL explícitas, NpgsqlDataReader con índices numéricos y un método común AddProductParameters(). Voy a conservar ese estilo, sin cambiar la arquitectura que ya funciona. Texto pegado(5).txt

## 1. Modificar PostgreSQL

### 1.1. Agregar las columnas

Ejecutá en PostgreSQL:

~~~sql
ALTER TABLE public.products
ADD COLUMN vat_rate NUMERIC(5,2) NOT NULL DEFAULT 21,
ADD COLUMN vat_category VARCHAR(15) NOT NULL DEFAULT 'TAXED';
~~~

Los productos existentes recibirán inicialmente:

* vat_rate = 21
* vat_category = 'TAXED'

Es un valor inicial supuesto para los registros existentes. Conviene revisar la clasificación fiscal de cada producto antes de emitir comprobantes.

### 1.2. Agregar las restricciones CHECK

Las tasas permitidas serán las mismas que ya admite sale_items:

* 0 %
* 2,5 %
* 5 %
* 10,5 %
* 21 %
* 27 %

Las categorías permitidas serán:

* TAXED: gravado.
* EXEMPT: exento.
* NOT_TAXED: no gravado.

Ejecutá:

~~~sql
ALTER TABLE public.products
ADD CONSTRAINT chk_products_vat_rate
CHECK (
    vat_rate IN (0, 2.5, 5, 10.5, 21, 27)
);

ALTER TABLE public.products
ADD CONSTRAINT chk_products_vat_category
CHECK (
    vat_category IN (
        'TAXED',
        'EXEMPT',
        'NOT_TAXED'
    )
);

ALTER TABLE public.products
ADD CONSTRAINT chk_products_vat_exemption
CHECK (
    vat_category = 'TAXED'
    OR vat_rate = 0
);
~~~

La última restricción garantiza que un producto exento o no gravado tenga una tasa de IVA igual a cero.

He mantenido el mismo criterio que ya utiliza sale_items: se admite TAXED con tasa cero, porque la restricción existente no excluye esa combinación.

### 1.3. Verificar las restricciones

Consultá su definición:

~~~sql
SELECT
    conname,
    pg_get_constraintdef(oid)
FROM pg_constraint
WHERE conrelid = 'public.products'::regclass
AND contype = 'c'
ORDER BY conname;
~~~

Y verificá los valores iniciales:

~~~sql
SELECT
    id,
    code,
    name,
    vat_rate,
    vat_category
FROM public.products
ORDER BY id;
~~~

## 2. Modificar Models/Product.cs

Agregá las dos propiedades después de SalePrice:

~~~cs
public decimal VatRate { get; set; } = 21m;

public string VatCategory { get; set; } = "TAXED";
~~~

El fragmento quedará así:

~~~cs
public decimal PurchasePrice { get; set; }

public decimal SalePrice { get; set; }

public decimal VatRate { get; set; } = 21m;

public string VatCategory { get; set; } = "TAXED";

public decimal Stock { get; set; }
~~~

Los valores predeterminados coinciden con los establecidos en PostgreSQL.

## 3. Modificar ProductWriteRequest.cs

No tengo todavía el contenido completo de tu clase ProductWriteRequest, por lo que no voy a reemplazarla suponiendo sus validaciones actuales.

Agregá estas propiedades dentro de la clase:

~~~cs
public decimal VatRate { get; set; } = 21m;

public string VatCategory { get; set; } = "TAXED";
~~~

Por ejemplo, el JSON enviado por el frontend deberá incluir:

~~~sjon
{
    "code": "ALIM001",
    "name": "Producto alimenticio",
    "salePrice": 1500.00,
    "vatRate": 21,
    "vatCategory": "TAXED"
}
~~~

Los nombres vatRate y vatCategory corresponden a la representación JSON habitual de las propiedades C# VatRate y VatCategory.

## 4. Modificar ProductService.cs

El servicio debe validar los valores fiscales antes de crear o modificar un producto. No alcanza con las restricciones de PostgreSQL: también conviene devolver un error comprensible antes de intentar guardar.

### 4.1. Agregar las tasas y categorías permitidas

Dentro de ProductService, agregá:

~~~cs
private static readonly HashSet<decimal> AllowedVatRates =
[
    0m,
    2.5m,
    5m,
    10.5m,
    21m,
    27m
];

private static readonly HashSet<string> AllowedVatCategories =
[
    "TAXED",
    "EXEMPT",
    "NOT_TAXED"
];
~~~

### 4.2. Agregar el método de validación

~~~cs
private static void ValidateVat(
    decimal vatRate,
    string? vatCategory)
{
    if (!AllowedVatRates.Contains(vatRate))
    {
        throw new ArgumentException(
            "La tasa de IVA no es válida."
        );
    }

    string category = vatCategory?
        .Trim()
        .ToUpperInvariant() ?? string.Empty;

    if (!AllowedVatCategories.Contains(category))
    {
        throw new ArgumentException(
            "La categoría de IVA no es válida."
        );
    }

    if (category != "TAXED" && vatRate != 0m)
    {
        throw new ArgumentException(
            "Los productos exentos o no gravados deben tener una tasa de IVA igual a cero."
        );
    }
}
~~~

### 4.3. Modificar CreateAsync

Antes de llamar al repositorio, agregá la validación:

~~~cs
ValidateVat(
    request.VatRate,
    request.VatCategory
);
~~~

Por ejemplo, la secuencia será:

~~~cs
await ValidateCategoryAsync(
    request.CategoryId,
    cancellationToken
);

ValidateVat(
    request.VatRate,
    request.VatCategory
);

var product = MapRequest(request);

return await _repository.CreateAsync(
    product,
    cancellationToken
);
~~~

Conservá la firma y el resto de las validaciones de tu método actual.

### 4.4. Modificar UpdateAsync

Aplicá exactamente la misma validación antes de llamar a _repository.UpdateAsync:

~~~cs
await ValidateCategoryAsync(
    request.CategoryId,
    cancellationToken
);

ValidateVat(
    request.VatRate,
    request.VatCategory
);

var product = MapRequest(request);
~~~

### 4.5. Modificar MapRequest

En el método que convierte ProductWriteRequest en Product, incorporá:

~~~cs
VatRate = request.VatRate,

VatCategory = request.VatCategory
    .Trim()
    .ToUpperInvariant(),
~~~

Por ejemplo, dentro del inicializador:

~~~cs
return new Product
{
    // Propiedades existentes...

    SalePrice = request.SalePrice,

    VatRate = request.VatRate,

    VatCategory = request.VatCategory
        .Trim()
        .ToUpperInvariant(),

    // Resto de las propiedades...
};
~~~

De esta manera, el servicio normaliza las categorías y evita que valores como taxed, Taxed o TAXED lleguen a PostgreSQL.

## 5. Modificar ProductRepository.cs

Esta es la parte que requiere más atención porque los valores fiscales deben incorporarse a todas las consultas que recuperan productos.

### 5.1. Modificar GetAllAsync

En el SELECT, agregá:

~~~cs
vat_rate,
vat_category
~~~

La consulta quedará:

~~~sql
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
~~~

### 5.2. Modificar GetByIdAsync

Agregá las mismas dos columnas al SELECT:

~~~sql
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
~~~

Así, cuando se abra un producto para modificarlo, el backend devolverá también su tasa y categoría de IVA.

### 5.3. Modificar CreateAsync

En el INSERT INTO products, agregá las dos columnas:

~~~sql
INSERT INTO products (
    category_id,
    code,
    barcode,
    name,
    description,
    unit,
    purchase_price,
    sale_price,
    vat_rate,
    vat_category,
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
    @vat_rate,
    @vat_category,
    @min_stock
)
RETURNING id;
~~~

### 5.4. Modificar UpdateAsync

En el UPDATE, incorporá:

~~~cs
vat_rate = @vat_rate,
vat_category = @vat_category,
~~~

La consulta completa quedará:

~~~sql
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
    vat_rate = @vat_rate,
    vat_category = @vat_category,
    min_stock = @min_stock
WHERE id = @id
AND active = TRUE;
~~~

### 5.5. Modificar AddProductParameters

Este método común se utiliza tanto para insertar como para modificar productos.

Agregá los parámetros:

~~~cs
command.Parameters.AddWithValue(
    "vat_rate",
    product.VatRate
);

command.Parameters.AddWithValue(
    "vat_category",
    product.VatCategory
);
~~~

Podés colocarlos después del parámetro sale_price.

### 5.6. Modificar MapProduct

Actualmente tu método recupera doce columnas, desde el índice 0 hasta el 11.

Como agregamos las dos columnas al final del SELECT, sus índices serán 12 y 13.

Agregá al inicializador:

~~~cs
VatRate = reader.GetDecimal(12),

VatCategory = reader.GetString(13)
~~~

El final del método quedará:

~~~cs
Stock = reader.GetDecimal(9),

MinStock = reader.GetDecimal(10),

Active = reader.GetBoolean(11),

VatRate = reader.GetDecimal(12),

VatCategory = reader.GetString(13)
~~~

### 5.7. Modificar SearchAsync

En la consulta selectSql, agregá también:

~~~sql
vat_rate,
vat_category
~~~

El fragmento de selección será:

~~~sql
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
~~~

No necesitás modificar countSql, porque solamente calcula la cantidad de registros.

Con esto, tanto la búsqueda como la paginación devolverán los valores fiscales de cada producto.

## 6. ¿Hay que modificar IProductRepository e IProductService?

No.

Las interfaces que compartiste utilizan Product y ProductWriteRequest como parámetros y resultados. Al agregar las propiedades a esos modelos, los métodos existentes ya podrán transportarlas.

Tampoco hace falta modificar ProductsController.cs: sus operaciones de creación y modificación ya reciben ProductWriteRequest, y las respuestas utilizan Product.

### 7. Modificar el frontend del ABM

Hay un detalle importante: los cambios anteriores permiten que el backend reciba y devuelva los valores fiscales, pero el formulario HTML y products.js también deben incorporarlos.

En el formulario de alta y modificación agregá dos controles:

Tasa de IVA

~~~html
<label for="vatRate">Tasa de IVA</label>

<select id="vatRate" name="vatRate">
    <option value="0">0 %</option>
    <option value="2.5">2,5 %</option>
    <option value="5">5 %</option>
    <option value="10.5">10,5 %</option>
    <option value="21" selected>21 %</option>
    <option value="27">27 %</option>
</select>
~~~

Categoría de IVA

~~~html
<label for="vatCategory">Categoría de IVA</label>

<select id="vatCategory" name="vatCategory">
    <option value="TAXED">Gravado</option>
    <option value="EXEMPT">Exento</option>
    <option value="NOT_TAXED">No gravado</option>
</select>
~~~

En products.js, al construir el objeto que se envía mediante POST o PUT, agregá:

~~~js
vatRate: Number(document.getElementById("vatRate").value),

vatCategory: document.getElementById("vatCategory").value
~~~

Cuando cargues un producto para modificarlo, asigná los valores recibidos:

~~~js
document.getElementById("vatRate").value = product.vatRate;

document.getElementById("vatCategory").value = product.vatCategory;
~~~

Importante: no dejes estos controles fuera del formulario de modificación. Si no se envían los valores, los inicializadores de ProductWriteRequest podrían hacer que se restablezca accidentalmente el IVA a 21 % TAXED.

También podés agregar las columnas de IVA a la tabla de productos para visualizar la información.

## 8. Compilación y pruebas

Una vez realizados los cambios:

~~~bash
dotnet build Comercio.sln
~~~

Después probá estas operaciones:

| Operación                        | Resultado esperado      |
|----------------------------------|-------------------------|
| Crear producto gravado al 21 %   | Correcto                |
| Crear producto gravado al 10,5 % | Correcto                |
| Crear producto exento al 0 %     | Correcto                |
| Crear producto no gravado al 0 % | Correcto                |
| Crear producto con IVA al 15 %   | Rechazado               |
| Crear producto exento al 21 %    | Rechazado               |
| Modificar la tasa de IVA         | Se actualiza PostgreSQL |
| Consultar un producto            | Devuelve ambos campos   |
| Buscar productos paginados       | Devuelve ambos campos   |

Para comprobar directamente los datos:

~~~sql
SELECT
    id,
    code,
    name,
    sale_price,
    vat_rate,
    vat_category
FROM public.products
ORDER BY id;
~~~

## 9. Resultado de los cambios

Flujo actualizado del ABM de Productos

<div style="display: flex; flex-direction: column; gap: 12px;">
    <div>
        <strong>HTML Form</strong>
        <div>Code, name, price, VAT rate and VAT category</div>
    </div>
    <div>
        <strong>ProductsController</strong>
    </div>
    <div>
        <strong>ProductService</strong>
        <div>Validates VAT rates and tax categories</div>
    </div>
    <div>
        <strong>ProductRepository</strong>
        <div>INSERT, UPDATE and SELECT using Npgsql</div>
    </div>
    <div>
        <strong>PostgreSQL · products</strong>
        <div>vat_rate</div>
        <div>vat_category</div>
        <div>CHECK constraints</div>
    </div>
</div>

Una última consideración: para que los cambios queden completamente integrados sin alterar el ABM que ya funciona, sería conveniente revisar el contenido real de ProductWriteRequest.cs, ProductService.cs y products.js. Con esos tres archivos puedo prepararte las versiones completas modificadas, conservando tus validaciones, nombres de funciones y comportamiento actual.
