# POS

La pantalla tendrá cuatro sectores:

1. Búsqueda de productos: lectura del código de barras o búsqueda por código y descripción.
2. Detalle de venta: productos agregados, cantidades, precios y posibilidad de eliminarlos.
3. Resumen: subtotal, descuentos, IVA y total.
4. Pagos: selección de medios de pago, posibilidad de pagos combinados y confirmación de la venta.

Identificadores que utilizará pos.js

Estos son los identificadores principales que vamos a conectar:

| Elemento               | Identificador        |
|------------------------|----------------------|
| Formulario de búsqueda | productSearchForm    |
| Código de barras       | productBarcode       |
| Mensaje de búsqueda    | productSearchMessage |
| Tabla de productos     | saleItemsBody        |
| Cliente                | saleCustomer         |
| Subtotal               | saleSubtotal         |
| Descuentos             | saleDiscount         |
| IVA                    | saleVat              |
| Total                  | saleTotal            |
| Contenedor de pagos    | salePayments         |
| Agregar pago           | addPaymentButton     |
| Importe pagado         | salePaidAmount       |
| Importe pendiente      | salePendingAmount    |
| Confirmar venta        | confirmSaleButton    |
| Cancelar venta         | cancelSaleButton     |

Importante: los importes mostrados en el navegador serán informativos. El backend calculará nuevamente los precios, descuentos, IVA y total, validará el stock y registrará la venta dentro de una transacción PostgreSQL.

El código ProductsController, dispone del endpoint necesario para incorporar productos al punto de venta. No hace falta modificar el controlador ni crear otro endpoint.

## 1. Endpoint para buscar por código de barras

La ruta es:

~~~thhp
GET /api/products/barcode/{code}
~~~

Por ejemplo, para buscar el código 7790070225023:

~~~thhp
GET /api/products/barcode/7790070225023
~~~

El controlador ejecuta:

~~~cs
var product = await _service.GetByBarcodeAsync(
    code,
    cancellationToken
);
***

Y devuelve:

* 200 OK: producto encontrado.
* 400 Bad Request: código vacío o inválido.
* 404 Not Found: no existe un producto activo con ese código.

La búsqueda ya contempla que el producto esté activo.

## 2. Función de búsqueda en pos.js

Podemos incorporar esta función para consultar el endpoint:

~~~js
// --------------------------------------------------
// Buscar producto por código de barras
// --------------------------------------------------

async function getProductByBarcode(code)
{
    const response = await fetch(
        `${API_BASE_URL}/products/barcode/${encodeURIComponent(code)}`,
        {
            method: "GET",
            credentials: "include",
            headers: {
                "Accept": "application/json"
            }
        }
    );

    if (response.status === 404) {
        throw new Error(
            "No se encontró un producto activo con ese código de barras."
        );
    }

    if (!response.ok) {
        throw new Error(await getApiError(response));
    }

    return await response.json();
}
~~~

También conviene corregir getApiError() para que reconozca la propiedad error, que utiliza tu controlador:

~~~cs
return data.error ||
    data.message ||
    data.detail ||
    data.title ||
    `Error HTTP ${response.status}`;
~~~

## 3. Cómo será el comportamiento

Cuando el cajero escanee un producto:

1. El lector introduce el código de barras en productBarcode.
2. Al presionar Enter, se ejecuta el evento submit de productSearchForm.
3. JavaScript consulta /api/products/barcode/{code}.
4. Si encuentra el producto, lo incorpora al detalle de venta.
5. Si ya estaba agregado, incrementa su cantidad.
6. Actualiza el resumen de la venta.
4. Necesito verificar el modelo Product

Antes de implementar el carrito, necesito conocer los nombres exactos de las propiedades que devuelve tu API para no inventar nombres ni calcular importes incorrectamente.

Compartime:

backend/Comercio.Api/Models/Product.cs

Con ese archivo podremos implementar correctamente:

* Código y descripción.
* Precio de venta sin IVA.
* Tasa y categoría de IVA.
* Cantidad.
* Importe por producto.
* Subtotal, IVA y total.

Así reutilizamos el modelo existente y mantenemos el cálculo fiscal coherente con la estructura de PostgreSQL y la futura emisión de comprobantes mediante ARCA.

## Importante

Se permite que el pago en efectivo supere el importe y el sistema calcula el vuelto. Por ejemplo: El importe que debe pagar el cliente es de 5582.90 y el cliente paga con un billete de 5000, más otro de 1000.

# Pagos combinados

La implementación los pagos combinados, permite agregar varios medios de pago a una misma venta y contemplando el vuelto cuando el efectivo entregado supera el importe pendiente.

En tu ejemplo:

| Concepto                              | Importe   |
|---------------------------------------|-----------|
| Total de la venta                     | $5.582,90 |
| Efectivo recibido (billete de $5.000) | $5.000,00 |
| Efectivo recibido (billete de $1.000) | $1.000,00 |
| Total recibido                        | $6.000,00 |
| Vuelto                                |   $417,10 |

El vuelto debe calcularse sobre el efectivo recibido, no confundirse con el importe de la venta. Además, el servidor debe validar y registrar los pagos: no debemos confiar en los totales calculados por JavaScript.

## 1. Cómo registraremos los pagos

Hay una cuestión contable importante: no conviene guardar los $6.000 como importe aplicado a la venta, porque el cliente solamente está pagando $5.582,90; los $417,10 restantes se devuelven.

Propongo distinguir:

* amount: importe efectivamente aplicado a la venta.
* received_amount: importe entregado por el cliente.
* sales.change_amount: vuelto devuelto al cliente.

Así, sale_payments.amount sumará exactamente el total de la venta, mientras que received_amount permitirá auditar cuánto dinero se recibió.

Esto también funcionará con pagos mixtos. Por ejemplo, si paga $3.000 con tarjeta y entrega $3.000 en efectivo, se aplicarán $3.000 de tarjeta y $2.582,90 de efectivo, y se devolverán $417,10.

## 2. Comportamiento de la pantalla

* Se podrán agregar y quitar filas de pago.
* Cada fila tendrá un medio de pago y un importe.
* Se admitirá repetir un medio de pago, por ejemplo, dos entregas de efectivo.
* El efectivo podrá superar el importe pendiente.
* Tarjetas y transferencias no generarán vuelto.
* Se mostrarán el total recibido, el importe pendiente y el vuelto.
* La venta solo podrá confirmarse cuando los pagos cubran el total.

# Implementavión de conjunto de pagos que hace el cliente

En la definición de la base de datos existe un punto concreto a cambiar: actualmente SaleRepository.CreateAsync() rechaza cualquier pago cuya suma supere el total de la venta. Esa validación impide registrar el efectivo excedente y, por lo tanto, el vuelto.

Se hace que el cálculo definitivo se realice dentro de la transacción del repositorio.

## 1. Regla de funcionamiento

Propongo que cada pago tenga dos importes:

* amount: importe aplicado a la venta.
* received_amount: importe recibido del cliente.

Para medios distintos del efectivo, ambos importes serán iguales. Para efectivo, el recibido puede ser superior al aplicado.

En el ejemplo, si se registran dos entregas de efectivo:

| Medio    | Recibido  | Aplicado  |
|----------|-----------|-----------|
| Efectivo | $5.000,00 | $5.000,00 |
| Efectivo | $1.000,00 | $582,90   |
| Total    | $6.000,00 | $5.582,90 |

El vuelto será $417,10.

Esto permite conservar cada entrega de efectivo por separado, sin registrar dinero devuelto como si fuera un pago de la venta.

## 2. Cambios en PostgreSQL

Las tablas actuales no tienen un campo para el vuelto ni para el efectivo recibido. Agregaremos ambos datos sin perder los registros existentes.

Ejecutá este SQL en PostgreSQL:

~~~sql
BEGIN;

ALTER TABLE public.sales
ADD COLUMN change_amount numeric(14,2) NOT NULL DEFAULT 0;

ALTER TABLE public.sales
ADD CONSTRAINT chk_sales_change_amount
CHECK (change_amount >= 0);

ALTER TABLE public.sale_payments
ADD COLUMN received_amount numeric(14,2);

UPDATE public.sale_payments
SET received_amount = amount;

ALTER TABLE public.sale_payments
ALTER COLUMN received_amount SET NOT NULL;

ALTER TABLE public.sale_payments
ADD CONSTRAINT chk_sale_payments_received_amount
CHECK (received_amount >= amount);

ALTER TABLE public.sale_payments
ADD CONSTRAINT chk_sale_payments_non_cash_received
CHECK (
    payment_method = 'CASH'
    OR received_amount = amount
);

COMMIT;
~~~

La restricción chk_sale_payments_received_amount garantiza que nunca se registre un importe aplicado superior al dinero recibido. La otra garantiza que tarjetas y transferencias no generen vuelto.

Los pagos anteriores conservarán su importe, porque se inicializa received_amount con el valor que ya tenían en amount.

## 3. Modificar SalePaymentRequest.cs

Como todavía estamos implementando el formulario de pagos, conviene que el DTO indique explícitamente cuánto dinero entrega el cliente.

Reemplazá el contenido de Models/Requests/SalePaymentRequest.cs por:

~~~cs
using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class SalePaymentRequest
{
    [Required]
    [StringLength(20)]
    public string PaymentMethod { get; set; } = string.Empty;

    public decimal ReceivedAmount { get; set; }

    [StringLength(100)]
    public string? Reference { get; set; }
}
~~~

Ahora ReceivedAmount representa el dinero entregado para cualquier medio de pago. El servidor determinará cuánto se aplica a la venta.

## 4. Reemplazar la validación de pagos en SaleRepository.cs

En CreateAsync(), reemplazá la sección que comienza en:

~~~cs
// 3. Comprobar los pagos.
~~~

y termina antes de:

~~~cs
// 4. Insertar la cabecera de la venta.
~~~

por este bloque:

~~~cs
// 3. Validar y calcular los pagos.

if (request.Payments.Count == 0)
{
    throw new ArgumentException(
        "La venta debe contener al menos un pago."
    );
}

var validPaymentMethods = new HashSet<string>
{
    "CASH",
    "DEBIT_CARD",
    "CREDIT_CARD",
    "TRANSFER",
    "OTHER"
};

decimal nonCashTotal = 0m;
decimal cashReceivedTotal = 0m;

foreach (var payment in request.Payments)
{
    if (!validPaymentMethods.Contains(payment.PaymentMethod))
    {
        throw new ArgumentException(
            $"El medio de pago {payment.PaymentMethod} no es válido."
        );
    }

    if (payment.ReceivedAmount <= 0 ||
        payment.ReceivedAmount !=
        SaleCalculator.RoundMoney(payment.ReceivedAmount))
    {
        throw new ArgumentException(
            "El importe recibido debe ser positivo y tener dos decimales."
        );
    }

    if (payment.PaymentMethod == "CASH")
    {
        cashReceivedTotal += payment.ReceivedAmount;
    }
    else
    {
        nonCashTotal += payment.ReceivedAmount;
    }
}

if (nonCashTotal > total)
{
    throw new InvalidOperationException(
        "Los pagos que no son en efectivo superan el total de la venta."
    );
}

decimal remainingAmount = total - nonCashTotal;

if (cashReceivedTotal < remainingAmount)
{
    throw new InvalidOperationException(
        "El importe recibido no alcanza para cubrir la venta."
    );
}

// El efectivo se aplica solamente hasta cubrir el importe pendiente.

decimal changeAmount = cashReceivedTotal - remainingAmount;

var calculatedPayments = new List<(
    string PaymentMethod,
    decimal Amount,
    decimal ReceivedAmount,
    string? Reference
)>();

// Primero se registran los medios que no son efectivo.

foreach (var payment in request.Payments)
{
    if (payment.PaymentMethod != "CASH")
    {
        calculatedPayments.Add((
            payment.PaymentMethod,
            payment.ReceivedAmount,
            payment.ReceivedAmount,
            payment.Reference
        ));
    }
}

// Después se distribuye el efectivo entre las entregas recibidas.

decimal cashRemaining = remainingAmount;

foreach (var payment in request.Payments)
{
    if (payment.PaymentMethod != "CASH")
    {
        continue;
    }

    decimal appliedAmount = Math.Min(
        payment.ReceivedAmount,
        cashRemaining
    );

    if (appliedAmount > 0)
    {
        calculatedPayments.Add((
            payment.PaymentMethod,
            appliedAmount,
            payment.ReceivedAmount,
            payment.Reference
        ));

        cashRemaining -= appliedAmount;
    }
}

if (cashRemaining != 0)
{
    throw new InvalidOperationException(
        "No fue posible distribuir correctamente los pagos."
    );
}
~~~

El cálculo se hace con los importes definitivos obtenidos de PostgreSQL, no con el total enviado por el navegador.

## 5. Guardar el vuelto en sales

En la consulta saleSql, agregá change_amount después de total:

~~~cs
other_taxes,
total,
change_amount
~~~

Y en VALUES, agregá @changeAmount después de @total:

~~~cs
@otherTaxes,
@total,
@changeAmount
~~~

Después, junto a los parámetros de la cabecera, agregá:

~~~cs
command.Parameters.AddWithValue(
    "changeAmount",
    changeAmount
);
~~~

## 6. Guardar los pagos en sale_payments

Reemplazá la sección que comienza con:

~~~cs
// 6. Registrar los pagos.
~~~

por:

~~~cs
// 6. Registrar los pagos.

foreach (var payment in calculatedPayments)
{
    const string paymentSql = """
        INSERT INTO sale_payments
        (
            sale_id,
            payment_method,
            amount,
            received_amount,
            cash_session_id,
            reference,
            user_id
        )
        VALUES
        (
            @saleId,
            @paymentMethod,
            @amount,
            @receivedAmount,
            @cashSessionId,
            @reference,
            @userId
        );
        """;

    await using var command =
        new NpgsqlCommand(
            paymentSql,
            connection,
            transaction
        );

    command.Parameters.AddWithValue("saleId", saleId);

    command.Parameters.AddWithValue(
        "paymentMethod",
        payment.PaymentMethod
    );

    command.Parameters.AddWithValue(
        "amount",
        payment.Amount
    );

    command.Parameters.AddWithValue(
        "receivedAmount",
        payment.ReceivedAmount
    );

    command.Parameters.AddWithValue(
        "cashSessionId",
        request.CashSessionId!.Value
    );

    command.Parameters.Add(
        "reference",
        NpgsqlDbType.Varchar
    ).Value = (object?)payment.Reference ?? DBNull.Value;

    command.Parameters.AddWithValue("userId", userId);

    await command.ExecuteNonQueryAsync(cancellationToken);
}
~~~

He utilizado request.CashSessionId!.Value porque la columna cash_session_id de sale_payments es NOT NULL. Antes de ejecutar este código, el flujo que invoque el repositorio deberá garantizar que existe una sesión abierta y proporcionar su identificador. La identidad del cajero y la sesión deben obtenerse del contexto autenticado del servidor, no confiarse al navegador.

## 7. Pruebas que debemos realizar

Una vez compilados y aplicados los cambios, estos son los resultados esperados:

| Total     | Medio de pago | Recibido  | Aplicado  | Vuelto  |
|-----------|---------------|-----------|-----------|---------|
| $5.582,90 | Efectivo      | $6.000,00 | $5.582,90 | $417,10 |
| $5.582,90 | Efectivo      | $5.000,00 | $5.000,00 | $0,00   |
| $5.582,90 | Tarjeta       | $3.000,00 | $3.000,00 | $0,00   |
| $5.582,90 | Efectivo      | $3.000,00 | $2.582,90 | $417,10 |
| $5.582,90 | Transferencia | $2.000,00 | $2.000,00 | $0,00   |
| $5.582,90 | Efectivo      | $4.000,00 | $3.582,90 | $417,10 |

En los dos últimos casos, el pago combinado cubre exactamente el importe de la venta.

Importante: todavía no hemos terminado la implementación. Falta conectar el nuevo DTO con el controlador y el servicio de ventas (que aún no existen), y después modificar pos.js para agregar filas, calcular el vuelto en pantalla y enviar receivedAmount.

El siguiente paso es implementar el controlador y el servicio de ventas, asegurando que la sesión de caja se obtenga del servidor y que el stock, la venta y los pagos se confirmen dentro de una única transacción.

# Botón "Confirmar venta"

Ahora que SaleRepository.CreateAsync recibe cashSessionId por separado, el siguiente paso es implementar el recorrido completo del botón Confirmar venta, desde el navegador hasta PostgreSQL.

La operación debe seguir este orden:

1. El usuario pulsa Confirmar venta.
2. JavaScript valida que haya artículos y que los pagos cubran el total.
3. JavaScript envía POST /api/sales, incluyendo los artículos, los pagos y los datos del cliente, si corresponde.
4. SalesController valida la cookie comercio_session y obtiene el usuario autenticado.
5. SaleService consulta la sesión de caja abierta y obtiene su Id.
6. SaleRepository registra la venta, los artículos, los pagos y los movimientos de stock en una única transacción.
7. Si todo se confirma, la API devuelve el identificador de la venta.
8. JavaScript limpia el carrito y los pagos solamente después de recibir una respuesta exitosa. Si ocurre un error, conserva el contenido para que pueda corregirse o reintentarse.

Es importante que el navegador no envíe el identificador de la sesión de caja como dato confiable. Ese valor lo obtiene el servicio en el servidor.

Implementación por etapas

Propongo avanzar en este orden, sin modificar las funciones que ya están probadas.

## Etapa 1. Backend

Crear:

* Interfaces/ISaleService.cs
* Services/SaleService.cs
* Controllers/SalesController.cs

El servicio será responsable de obtener la sesión de caja abierta y llamar al repositorio:

~~~cs
var session = await _cashSessionRepository.GetCurrentAsync(
    cancellationToken
);

if (session is null)
{
    throw new InvalidOperationException(
        "No hay una sesión de caja abierta."
    );
}

var saleId = await _saleRepository.CreateAsync(
    request,
    userId,
    session.Id,
    saleType,
    pointOfSale,
    cancellationToken
);
~~~

Este fragmento ilustra el flujo; adaptaremos la llamada a la firma real de GetCurrentAsync y resolveremos saleType y pointOfSale según la configuración existente.

## Etapa 2. Registrar el servicio en Program.cs

Agregar:

~~~cs
builder.Services.AddScoped<ISaleService, SaleService>();
~~~

## Etapa 3. Implementar el botón en pos.js

Crear confirmSale() y conectarla al evento:

~~~javascript
confirmSaleButton.addEventListener(
    "click",
    confirmSale
);
~~~

La función enviará los datos a /api/sales, utilizando credentials: "include" para transmitir la cookie de autenticación.

## Etapa 4. Pruebas

Comprobaremos:

* Venta con un único medio de pago.
* Venta con pagos combinados.
* Cálculo correcto del vuelto.
* Descuento de stock.
* Registro de los movimientos de stock.
* Rechazo de venta sin caja abierta.
* Conservación del carrito ante errores.
* Limpieza del carrito después de confirmar correctamente.

# ¿Dónde obtener saleType y pointOfSale?

Como no existe todavía un modelo ni un repositorio para arca_configuration, no conviene introducir valores fijos en SaleService. El tipo de comprobante depende de la condición fiscal del emisor y el punto de venta debe coincidir con el configurado en ARCA.

## 1. Modificar SaleCreateRequest.cs

Eliminá esta propiedad:

~~~cs
public long? CashSessionId { get; set; }
~~~

El cliente no debe enviar el identificador de la sesión de caja. El servicio lo obtendrá mediante ICashSessionRepository.

El resto del modelo puede permanecer sin cambios.

## 2. Crear Interfaces/ISaleService.cs

Utilizaremos una interfaz independiente para el servicio:

~~~cs
using Comercio.Api.Models.Requests;

namespace Comercio.Api.Interfaces;

public interface ISaleService
{
    Task<long> CreateAsync(
        SaleCreateRequest request,
        long userId,
        CancellationToken cancellationToken = default
    );
}
~~~

El controlador solamente necesitará enviar la solicitud y el identificador del usuario autenticado. La sesión de caja y los parámetros de facturación serán responsabilidad del backend.

## 3. Estructura de SaleService

El servicio tendrá estas dependencias:

~~~cs
private readonly ISaleRepository _saleRepository;
private readonly ICashSessionRepository _cashSessionRepository;
~~~

Y su responsabilidad será:

* Verificar que exista una sesión de caja abierta.
* Obtener session.Id.
* Obtener el tipo de comprobante y el punto de venta de la configuración.
* Invocar ISaleRepository.CreateAsync.
* Devolver el identificador de la venta.

# Completar SaleService.cs y SalesController.cs con código definitivo, y luego conectar el botón Confirmar venta en pos.js.

Con la definición de la tabla public sales, se puede establecer cómo debe integrarse la configuración ARCA con las ventas.

## 1. Relación entre invoice_type y sale_type

Los campos representan el mismo concepto: el código del tipo de comprobante.

Por lo tanto, al crear una venta:

|--------------------|---------------|
| arca_configuration | sales         |
| invoice_type       | sale_type     |
| point_of_sale      | point_of_sale |

El repositorio de ventas puede conservar sus parámetros actuales:

~~~cs
long cashSessionId,
short saleType,
short pointOfSale
~~~

Pero será SaleService quien obtenga esos valores de la configuración, no el frontend.

## 2. No debemos asumir que habrá una sola configuración activa

Hay un detalle importante: ARCA contempla distintos tipos de comprobante (A, B, C, etc.). Por eso, la tabla puede necesitar varias configuraciones activas, diferenciadas por invoice_type.

Por ejemplo, conceptualmente:

| environment  | cuit            | point_of_sale | invoice_type | active |
|--------------|-----------------|---------------|--------------|--------|
| HOMOLOGATION | CUIT del emisor |             1 |           11 |   true |
| HOMOLOGATION | CUIT del emisor |             1 |            6 |   true |

Los valores son ilustrativos, no una configuración para insertar todavía.

El servicio deberá determinar qué tipo de comprobante corresponde al cliente y recuperar la configuración activa correspondiente.

## 3. Falta definir una regla fiscal necesaria

La tabla arca_configuration no contiene la condición fiscal del emisor. Sin ese dato no podemos determinar correctamente qué comprobante corresponde emitir según la condición fiscal del cliente.

¿Luciana López es titular de Mercado María Luz ante ARCA? ¿Cuál es la condición fiscal del Luciana López ante ARCA, o del titular del comercio, si no es Luciana López?

Por ejemplo: Responsable Inscripto, Monotributista o Exento.

Esto es necesario para implementar correctamente la selección del invoice_type y evitar que el sistema genere ventas con un tipo de comprobante incorrecto.

# Aprendizaje

Recordar que esta es una aplicación web que estoy haciebndo para aprendizaja, por lo tanto no tiene un usuario determinado, no puedo conocer su condición fiscal ante ARCA. Para continuar supongamos que es "Responsable Inscripto".

No necesitamos conocer ningún CUIT ni dato fiscal real. Utilizaremos valores de prueba cuando llegue el momento de configurar ARCA.

## 1. Criterio fiscal provisional

Para un emisor Responsable Inscripto, consideraremos estos tipos de comprobante:

| Tipo de comprobante | Código ARCA |
|---------------------|-------------|
| Factura A           |           1 |
| Factura B           |           6 |
| Nota de Débito A    |           2 |
| Nota de Crédito A   |           3 |
| Nota de Débito B    |           7 |
| Nota de Crédito B   |           8 |

Para las ventas habituales:

* Cliente Responsable Inscripto: Factura A.
* Cliente Monotributista: Factura B.
* Cliente Consumidor Final: Factura B.
* Cliente Exento: Factura B.

Estos criterios son nuestra hipótesis de implementación para el proyecto; más adelante podremos ampliar las reglas fiscales.

## 2. Cómo continuaremos con el código

Propongo mantener esta separación de responsabilidades:

~~~text
SalesController
      |
      v
SaleService
      |
      +---- IAuthService
      |
      +---- ICashSessionRepository
      |
      +---- IArcaConfigurationRepository
      |
      +---- ISaleRepository
                    |
                    v
                 PostgreSQL
~~~

SaleService se encargará de:

1. Verificar que exista una sesión de caja abierta.
2. Obtener la configuración ARCA correspondiente.
3. Determinar el tipo de comprobante.
4. Invocar SaleRepository.CreateAsync.
5. Devolver el identificador de la venta.

SaleRepository continuará encargándose de las operaciones transaccionales de venta, pagos, IVA y stock.

## 3. Una decisión para evitar problemas posteriores

Aunque inicialmente supongamos que el emisor es Responsable Inscripto, no debemos codificar permanentemente ese supuesto dentro de SaleService.

Conviene que la condición fiscal del emisor sea una configuración del sistema. Así, si posteriormente queremos probar otro escenario fiscal, podremos hacerlo sin modificar la lógica de ventas.

# Implementación de ArcaConfiguration y su repositorio

Como arca_configuration todavía no tiene registros, el repositorio debe poder devolver null cuando no encuentre una configuración activa. En ese caso, SaleService deberá impedir la confirmación de la venta y devolver un conflicto claro, en lugar de inventar un punto de venta o un tipo de comprobante.

Primero implementaremos el modelo y el repositorio; después los servicios y el controlador.

## Etapa 1: ArcaConfiguration y su repositorio

Voy a utilizar invoice_type como criterio de búsqueda, porque puede haber más de una configuración activa: por ejemplo, una para Factura A y otra para Factura B.

El método tendrá este comportamiento:

* Si encuentra una configuración activa para el tipo solicitado, la devuelve.
* Si no encuentra ninguna, devuelve null.
* Si encuentra más de una para el mismo tipo, genera una excepción. Así evitamos elegir arbitrariamente una configuración.

### 1. Models/ArcaConfiguration.cs

Crear el archivo:

backend/Comercio.Api/Models/ArcaConfiguration.cs

~~~cs
namespace Comercio.Api.Models;

public sealed class ArcaConfiguration
{
    public long Id { get; set; }

    public string Environment { get; set; } = string.Empty;

    public string Cuit { get; set; } = string.Empty;

    public short PointOfSale { get; set; }

    public short InvoiceType { get; set; }

    public bool Active { get; set; }
}
~~~

### 2. Interfaces/IArcaConfigurationRepository.cs

Crear el archivo:

backend/Comercio.Api/Interfaces/IArcaConfigurationRepository.cs

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Interfaces;

public interface IArcaConfigurationRepository
{
    Task<ArcaConfiguration?> GetActiveByInvoiceTypeAsync(
        short invoiceType,
        CancellationToken cancellationToken = default
    );
}


3. Repositories/ArcaConfigurationRepository.cs
Crear el archivo:

backend/Comercio.Api/Repositories/ArcaConfigurationRepository.cs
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
~~~

### 4. Registrar el repositorio en Program.cs

En la sección de repositorios y servicios, agregar:

~~~cs
builder.Services.AddScoped<
    IArcaConfigurationRepository,
    ArcaConfigurationRepository
>();
~~~

Por ejemplo, junto al registro de ISaleRepository:

~~~cs
builder.Services.AddScoped<ISaleRepository, SaleRepository>();

builder.Services.AddScoped<
    IArcaConfigurationRepository,
    ArcaConfigurationRepository
>();
~~~

No hace falta modificar ninguna tabla ni insertar registros para implementar esta primera etapa.

### 5. Comprobación de compilación

Desde el directorio de la solución:

~~~bash
dotnet build
~~~

Primera etapa implementada

Cuando compile correctamente, tendremos el acceso a la configuración ARCA preparado, aunque todavía no haya registros.

Una aclaración para la siguiente etapa: el repositorio devuelve la configuración correspondiente al tipo de comprobante solicitado, pero todavía no determina qué tipo corresponde al cliente. Esa decisión quedará en SaleService, donde aplicaremos provisionalmente el supuesto de emisor Responsable Inscripto.

Cuando compruebes que compila, continuamos con SaleService y SalesController, incluyendo la validación de sesión de caja y la respuesta HTTP adecuada cuando no exista configuración ARCA.

# Implementaciín de SaleService y SalesController

Respetando la estructura que ya funciona. Vamos a conectar la configuración ARCA con la confirmación de ventas.

El flujo será el siguiente:

1. SalesController valida la cookie de autenticación.
2. SaleService obtiene la sesión de caja abierta.
3. Determina el tipo de comprobante según la condición fiscal del cliente, bajo nuestro supuesto de emisor Responsable Inscripto.
4. Busca la configuración ARCA activa para ese comprobante.
5. Si no existe, devuelve un conflicto HTTP 409, sin registrar la venta ni descontar stock.
6. Si existe, llama a SaleRepository.CreateAsync, que realiza las operaciones de venta, pagos y stock en su transacción.

Como todavía no hay registros en arca_configuration, es esperable que la primera confirmación de venta responda HTTP 409 con un mensaje indicando que falta configurar ARCA.

## Etapa 2: SaleService

Vamos a mantener el supuesto fiscal acordado:

* Emisor: Responsable Inscripto.
* Cliente Responsable Inscripto: Factura A, código 1.
* Los demás clientes contemplados inicialmente: Factura B, código 6.

La condición fiscal del cliente se normalizará antes de decidir el comprobante. Si no está informada, se considerará Consumidor Final para este escenario de aprendizaje.

## 1. Interfaces/ISaleService.cs

Crear:

backend/Comercio.Api/Interfaces/ISaleService.cs

~~~cs
using Comercio.Api.Models.Requests;

namespace Comercio.Api.Interfaces;

public interface ISaleService
{
    Task<long> CreateAsync(
        SaleCreateRequest request,
        long userId,
        CancellationToken cancellationToken = default
    );
}
~~~

## 2. Services/SaleService.cs

Crear:

backend/Comercio.Api/Services/SaleService.cs

~~~cs
using Comercio.Api.Interfaces;
using Comercio.Api.Models.Requests;
using Comercio.Api.Repositories;

namespace Comercio.Api.Services;

public sealed class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICashSessionRepository _cashSessionRepository;
    private readonly IArcaConfigurationRepository _arcaConfigurationRepository;

    public SaleService(
        ISaleRepository saleRepository,
        ICashSessionRepository cashSessionRepository,
        IArcaConfigurationRepository arcaConfigurationRepository)
    {
        _saleRepository = saleRepository;
        _cashSessionRepository = cashSessionRepository;
        _arcaConfigurationRepository = arcaConfigurationRepository;
    }

    public async Task<long> CreateAsync(
        SaleCreateRequest request,
        long userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            throw new ArgumentException(
                "El usuario no es válido."
            );
        }

        if (request.Items.Count == 0)
        {
            throw new ArgumentException(
                "La venta debe contener al menos un producto."
            );
        }

        // 1. Comprobar que exista una sesión de caja abierta.

        var cashSession = await _cashSessionRepository.GetCurrentAsync(
            cancellationToken
        );

        if (cashSession is null)
        {
            throw new InvalidOperationException(
                "No se puede confirmar la venta porque no existe " +
                "una sesión de caja abierta."
            );
        }

        // 2. Determinar el tipo de comprobante.

        short invoiceType = GetInvoiceType(
            request.CustomerTaxCondition
        );

        // 3. Obtener la configuración ARCA correspondiente.

        var arcaConfiguration =
            await _arcaConfigurationRepository.GetActiveByInvoiceTypeAsync(
                invoiceType,
                cancellationToken
            );

        if (arcaConfiguration is null)
        {
            throw new InvalidOperationException(
                $"No existe una configuración ARCA activa para el " +
                $"tipo de comprobante {invoiceType}. " +
                "Configure el ambiente, CUIT y punto de venta antes " +
                "de confirmar ventas."
            );
        }

        // 4. Crear la venta y registrar pagos y movimientos de stock.

        return await _saleRepository.CreateAsync(
            request,
            userId,
            cashSession.Id,
            arcaConfiguration.InvoiceType,
            arcaConfiguration.PointOfSale,
            cancellationToken
        );
    }

    private static short GetInvoiceType(string? customerTaxCondition)
    {
        string condition = customerTaxCondition?
            .Trim()
            .ToUpperInvariant()
            .Replace(" ", "_")
            .Replace("-", "_")
            ?? string.Empty;

        return condition switch
        {
            "RESPONSABLE_INSCRIPTO" => 1,

            "RI" => 1,

            "MONOTRIBUTISTA" => 6,

            "CONSUMIDOR_FINAL" => 6,

            "EXENTO" => 6,

            "NO_RESPONSABLE" => 6,

            "" => 6,

            _ => throw new ArgumentException(
                "La condición fiscal del cliente no es válida: " +
                customerTaxCondition
            )
        };
    }
}
~~~

Una precisión: esta selección fiscal es provisional y deliberadamente simplificada. No es todavía una implementación completa de las reglas de facturación de ARCA. Más adelante habrá que contemplar también las condiciones documentales y fiscales del receptor.

## 3. Controllers/SalesController.cs

Crear:

backend/Comercio.Api/Controllers/SalesController.cs

El controlador utilizará el mismo mecanismo de autenticación por cookie que CashSessionsController.

~~~cs
using Comercio.Api.Interfaces;
using Comercio.Api.Models.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/sales")]
public sealed class SalesController : ControllerBase
{
    private const string CookieName = "comercio_session";

    private readonly IAuthService _authService;
    private readonly ISaleService _saleService;

    public SalesController(
        IAuthService authService,
        ISaleService saleService)
    {
        _authService = authService;
        _saleService = saleService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SaleCreateRequest request,
        CancellationToken cancellationToken)
    {
        var user = await GetAuthenticatedUserAsync(
            cancellationToken
        );

        if (user is null)
        {
            return Unauthorized(new
            {
                message = "La sesión de usuario no es válida."
            });
        }

        try
        {
            long saleId = await _saleService.CreateAsync(
                request,
                user.Id,
                cancellationToken
            );

            return Ok(new
            {
                saleId,
                message = "La venta se registró correctamente."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    private async Task<Models.AuthenticatedUser?>
        GetAuthenticatedUserAsync(
            CancellationToken cancellationToken)
    {
        if (!Request.Cookies.TryGetValue(
            CookieName,
            out string? token))
        {
            return null;
        }

        var user = await _authService.GetSessionUserAsync(
            token,
            cancellationToken
        );

        if (user is null)
        {
            Response.Cookies.Delete(CookieName);
        }

        return user;
    }
}
~~~

El endpoint será:

~~~http
POST /api/sales
~~~

Y devolverá, por ejemplo, cuando la venta se registre:

~~~json
{
  "saleId": 125,
  "message": "La venta se registró correctamente."
}
~~~

Si no hay sesión de caja abierta o falta la configuración ARCA, devolverá HTTP 409 con el mensaje correspondiente.

## 4. Corregir el using del controlador

Para que el tipo AuthenticatedUser se resuelva correctamente, agregá:

~~~cs
using Comercio.Api.Models;
~~~

Y reemplazá la declaración del método auxiliar por:

~~~cs
private async Task<AuthenticatedUser?> GetAuthenticatedUserAsync(
    CancellationToken cancellationToken)
~~~

## 5. Registrar SaleService en Program.cs

En la sección de servicios, agregá:

~~~cs
builder.Services.AddScoped<ISaleService, SaleService>();
~~~

La sección correspondiente quedará así:

~~~cs
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<ISaleService, SaleService>();

builder.Services.AddScoped<
    IArcaConfigurationRepository,
    ArcaConfigurationRepository
>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICashSessionRepository, CashSessionRepository>();
builder.Services.AddScoped<ICashSessionService, CashSessionService>();
~~~

Conservá los demás registros que ya tenés.

## 6. Comprobar la interfaz ISaleRepository

Para que el servicio anterior compile, la interfaz debe tener esta firma, incluyendo cashSessionId:

~~~cs
using Comercio.Api.Models.Requests;

namespace Comercio.Api.Repositories;

public interface ISaleRepository
{
    Task<long> CreateAsync(
        SaleCreateRequest request,
        long userId,
        long cashSessionId,
        short saleType,
        short pointOfSale,
        CancellationToken cancellationToken = default
    );
}
~~~

Esto es importante: cashSessionId procede de la sesión de caja recuperada por el backend, no del navegador.

## 7. Eliminar CashSessionId de SaleCreateRequest

Si todavía existe esta propiedad:

~~~cs
public long? CashSessionId { get; set; }
~~~

eliminala. La sesión de caja se determina exclusivamente en el servidor.

## 8. Compilar

Desde el directorio de la solución:

~~~bash
dotnet build
~~~

### Resultado esperado

Confirmación de una venta

1. Autenticación mediante comercio_session.
2. Comprobación de sesión de caja abierta.
3. Determinación del tipo de factura A o B.
4. Consulta de configuración ARCA activa.
5. Registro transaccional de venta, pagos y movimientos de stock.

### Respuestas HTTP

| Situación                      | Respuesta        |
|--------------------------------|------------------|
| Venta registrada               | 200 OK           |
| Usuario no autenticado         | 401 Unauthorized |
| Datos incorrectos              | 400 Bad Request  |
| Caja cerrada                   | 409 Conflict     |
| Configuración ARCA inexistente | 409 Conflict     |
| Stock insuficiente             | 409 Conflict     |

Importante para las pruebas: como arca_configuration está vacía, una venta no llegará a SaleRepository. Esto es intencional: no se insertará ninguna venta ni se modificará el stock mientras falte la configuración.

Cuando ejecutes dotnet build, compartime cualquier error que aparezca o confirmame que compiló. Después probaremos el endpoint y verificaremos que el HTTP 409 no produzca cambios en PostgreSQL.

# Corrección de error

Luego de abrir una caja, se visualiza el mensaje "<Nombre del producto> agregado correctamente." en color verde y los "Medios de pago" de la útima factura que el cajero realizó antes de cerrar la caja la última vez.

El problema se corrige reinicializando el estado visual del punto de venta cuando se abre una nueva sesión de caja.

Hay que limpiar dos estados independientes:

Mensaje de producto: borrar el mensaje anterior que muestra showMessage() (por ejemplo, «Producto agregado correctamente»).

Medios de pago: eliminar las filas de pago que quedaron en el formulario anterior y recalcular el resumen para que los importes pagados, pendientes y el vuelto comiencen en cero.

Esto debe hacerse al abrir la caja, no al iniciar sesión del usuario: la sesión del cajero puede continuar mientras se abren y cierran distintas sesiones de caja.

La causa está en showOpenCashSession(session): actualmente vacía saleItems, pero no limpia productSearchMessage ni el contenedor salePayments. Por eso permanecen visibles datos de la venta anterior.

## 1. Agregar una función para reiniciar la venta

En `backend/Comercio.Api/wwwroot/js/pos.js`, agregá esta función antes de `showOpenCashSession()`:

~~~js
// --------------------------------------------------
// Reiniciar el formulario de una nueva venta
// --------------------------------------------------

function resetSaleForm()
{
    // Vaciar productos de la venta.
    saleItems = [];

    // Reiniciar el importe total.
    currentSaleTotal = 0;

    // Limpiar el mensaje de búsqueda de productos.
    showMessage(productSearchMessage, "");

    // Limpiar el código de barras.
    productSearchForm.reset();

    // Eliminar todos los medios de pago anteriores.
    salePayments.replaceChildren();

    // Actualizar detalle, totales y resumen de pagos.
    renderSaleItems();
}
~~~

La llamada a renderSaleItems() actualizará también el resumen de pagos mediante updateSaleSummary() y updatePaymentSummary(). Por lo tanto, los importes pagados y pendientes volverán a cero.

## 2. Modificar showOpenCashSession(session)

Buscá este fragmento dentro de esa función:

~~~js
    saleItems = [];

    renderSaleItems();

    productBarcode.focus();
~~~

Reemplazalo por:

~~~js
    resetSaleForm();

    productBarcode.focus();
~~~

No necesitás modificar addPaymentRow(), updatePaymentSummary() ni la función que agrega productos.

Recordar que luego de modificar:

* /home/llopez/Projects/aplicWebdotnet10/backend/Comercio.Api/wwwroot/css/site.css
* /home/llopez/Projects/aplicWebdotnet10/backend/Comercio.Api/wwwroot/css/pos.css
* /home/llopez/Projects/aplicWebdotnet10/backend/Comercio.Api/wwwroot/js/products.js
* /home/llopez/Projects/aplicWebdotnet10/backend/Comercio.Api/wwwroot/js/pos.js
* /home/llopez/Projects/aplicWebdotnet10/backend/Comercio.Api/wwwroot/index.html
* /home/llopez/Projects/aplicWebdotnet10/backend/Comercio.Api/wwwroot/pos.html

Es necesario copiarlos al servicio de apache2:

~~~bash
cd /home/llopez/Projects/aplicWebdotnet10/
/usr/bin/su root --command="/usr/bin/cp --verbose backend/Comercio.Api/wwwroot/css/site.css /var/www/html/comercioLu2/css/;/usr/bin/cp --verbose backend/Comercio.Api/wwwroot/css/pos.css /var/www/html/comercioLu2/css/;/usr/bin/cp --verbose backend/Comercio.Api/wwwroot/js/products.js /var/www/html/comercioLu2/js/;/usr/bin/cp --verbose backend/Comercio.Api/wwwroot/js/pos.js /var/www/html/comercioLu2/js/;/usr/bin/cp --verbose backend/Comercio.Api/wwwroot/index.html /var/www/html/comercioLu2/;/usr/bin/cp --verbose backend/Comercio.Api/wwwroot/pos.html /var/www/html/comercioLu2/"
~~~

## 3. Resultado esperado

Al abrir una nueva sesión de caja:

No aparecerá el mensaje verde del último producto agregado.

El código de barras estará vacío.

El detalle de productos estará vacío.

No aparecerán los medios de pago de la factura anterior.

El importe pagado será $ 0,00.

El importe pendiente será $ 0,00.

El vuelto será $ 0,00.

El botón Confirmar venta permanecerá deshabilitado hasta que se incorporen productos y se completen los pagos.

El mensaje «La caja se abrió correctamente. Ya podés comenzar a registrar ventas» seguirá apareciendo, porque corresponde a la apertura de caja y no a una operación anterior.

Importante: esta función también se ejecuta cuando se consulta una sesión de caja que ya estaba abierta al cargar la página. Eso es conveniente: si se recarga el POS, tampoco deberían recuperarse productos o pagos de una venta que no llegó a confirmarse.

Una vez aplicado el cambio, probá cerrar la caja, abrirla nuevamente y verificar que el punto de venta comience vacío.

## Error javascript en ""

¿Es correcto que la siguiente instrucción, genere error 401 (Unauthorized) en pos.js cuando ningún usuario está autenticado y pos.html muestra el diálogo "Iniciar sesión"?

~~~js
    const response = await fetch(
        ${API_BASE_URL}/auth/me,
        {
            method: "GET",
            credentials: "include",
            headers: {
                "Accept": "application/json"
            }
        }
    );
~~~

Sí. Es correcto y es el comportamiento esperado que GET /api/auth/me devuelva HTTP 401 Unauthorized cuando ningún usuario está autenticado.

La respuesta 401 no significa que exista un error en la aplicación: indica que el servidor no encontró una sesión válida en la cookie comercio_session.

El flujo debería funcionar así:

1. pos.js ejecuta fetch() para consultar /auth/me.
2. El navegador envía la cookie, si existe, debido a credentials: "include".
3. Si no hay una sesión válida, el backend responde 401.
4. pos.js interpreta ese resultado y muestra el diálogo Iniciar sesión.
5. Si el usuario inicia sesión correctamente, se vuelve a consultar /auth/me y se muestra la interfaz del punto de venta.

Importante: conviene tratar el 401 como una situación normal, no como una excepción inesperada.

Por ejemplo:

~~~js
async function checkAuthentication() {
    try {
        const response = await fetch(
            `${API_BASE_URL}/auth/me`,
            {
                method: "GET",
                credentials: "include",
                headers: {
                    "Accept": "application/json"
                }
            }
        );

        if (response.status === 401) {
            showLoginDialog();
            return false;
        }

        if (!response.ok) {
            throw new Error(
                `Error al verificar autenticación: HTTP ${response.status}`
            );
        }

        const user = await response.json();

        showAuthenticatedInterface(user);

        return true;

    } catch (error) {
        console.error(error);
        return false;
    }
}
~~~

Los nombres showLoginDialog() y showAuthenticatedInterface() representan las funciones de tu interfaz; deben coincidir con las que ya tengas implementadas.

En conclusión: un 401 cuando no hay usuario autenticado es correcto. Lo que hay que evitar es que ese resultado genere un mensaje de error técnico innecesario en la consola o en la interfaz del usuario.
