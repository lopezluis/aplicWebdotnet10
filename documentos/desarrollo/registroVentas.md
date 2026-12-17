# Registro de Ventas

Implementemos el proceso de registro de ventas, con confirmación ISSUED. La idea para el módulo de facturación es contar con una pantalla para que el cobrador pueda ingresar en forma contínua los códigos de barras de cada producto que el cliente compra.

En lugar de presentar un formulario tradicional para cargar una venta, vamos a construir una pantalla de punto de venta (POS), pensada para que el cobrador trabaje continuamente con un lector de códigos de barras.

El objetivo es que el cobrador atienda rápidamente al cliente, reduzca errores de carga y utilice una interacción sencilla.

Diseñemos esta pantalla teniendo en cuenta que el cobrador debe poder operar prácticamente sin utilizar el mouse.

## 1. Diseño funcional de la pantalla de facturación

La pantalla tendrá tres áreas principales:

<div style="border: 1px solid #d1d5db; border-radius: 10px; padding: 16px; max-width: 620px; font-family: Arial, sans-serif; color: #1f2937;">
    <div style="display: flex; justify-content: space-between; align-items: center;">
        <strong>Comercio Gestión Comercial</strong>
        <span style="background-color: #dcfce7; color: #166534; padding: 4px 9px; border-radius: 12px; font-size: 12px;">Caja abierta</span>
    </div>
    <hr style="border: 0; border-top: 1px solid #d1d5db; margin: 14px 0;">
    <h2 style="font-size: 22px; margin: 0 0 16px 0;">Nueva venta</h2>
    <div style="display: flex; justify-content: space-between; margin-bottom: 14px;">
        <span style="color: #6b7280;">Cliente</span>
        <strong>Consumidor final</strong>
    </div>
    <div style="background-color: #f3f4f6; border-radius: 8px; padding: 14px; margin-bottom: 18px;">
        <div style="font-weight: bold; margin-bottom: 12px;">&#128247; Lectura de productos</div>
        <div style="background-color: #ffffff; border: 1px solid #d1d5db; border-radius: 6px; padding: 12px;">
            <div style="font-size: 12px; color: #6b7280; margin-bottom: 6px;">Código de barras</div>
            <div style="font-size: 25px; font-weight: bold;">7790000000000</div>
            <div style="font-size: 12px; color: #6b7280; margin-top: 6px;">Campo enfocado para el próximo escaneo</div>
        </div>
        <div style="font-size: 12px; color: #6b7280; margin-top: 10px;">El lector ingresa el código y envía Enter.</div>
    </div>
    <h3 style="font-size: 16px; margin-bottom: 10px;">Detalle de productos</h3>
    <table style="width: 100%; border-collapse: collapse; font-size: 14px;">
        <thead>
            <tr style="border-bottom: 1px solid #d1d5db;">
                <th style="text-align: left; padding: 9px 5px;">Producto</th>
                <th style="text-align: right; padding: 9px 5px;">Cantidad</th>
                <th style="text-align: right; padding: 9px 5px;">Importe</th>
            </tr>
        </thead>
        <tbody>
            <tr style="border-bottom: 1px solid #e5e7eb;">
                <td style="padding: 9px 5px;">Arroz 1 kg</td>
                <td style="text-align: right; padding: 9px 5px;">2</td>
                <td style="text-align: right; padding: 9px 5px;">$3.000</td>
            </tr>
            <tr style="border-bottom: 1px solid #e5e7eb;">
                <td style="padding: 9px 5px;">Aceite 900 ml</td>
                <td style="text-align: right; padding: 9px 5px;">1</td>
                <td style="text-align: right; padding: 9px 5px;">$2.500</td>
            </tr>
            <tr style="border-bottom: 1px solid #e5e7eb;">
                <td style="padding: 9px 5px;">Leche 1 litro</td>
                <td style="text-align: right; padding: 9px 5px;">3</td>
                <td style="text-align: right; padding: 9px 5px;">$4.800</td>
            </tr>
        </tbody>
    </table>
    <hr style="border: 0; border-top: 1px solid #d1d5db; margin: 16px 0;">
    <div style="display: flex; justify-content: space-between; align-items: center;">
        <strong>Total de la venta</strong>
        <strong style="font-size: 25px; color: #16a34a;">$10.300</strong>
    </div>
    <div style="display: flex; justify-content: space-between; margin: 16px 0 10px 0;">
        <span style="color: #6b7280; font-size: 14px;">Medio de pago</span>
        <strong>Efectivo</strong>
    </div>
    <div style="border: 1px solid #d1d5db; border-radius: 6px; padding: 12px;">
        <div style="display: flex; justify-content: space-between; margin-bottom: 10px;">
            <span style="color: #6b7280; font-size: 14px;">Recibido</span>
            <strong>$10.500</strong>
        </div>
        <div style="display: flex; justify-content: space-between;">
            <span style="color: #6b7280; font-size: 14px;">Vuelto</span>
            <strong>$200</strong>
        </div>
    </div>
    <div style="background-color: #f3f4f6; border-radius: 6px; padding: 16px; margin-top: 16px; text-align: center;">
        <strong style="font-size: 18px;">CONFIRMAR VENTA</strong>
        <div style="font-size: 12px; color: #6b7280; margin-top: 5px;">Confirmación y emisión de comprobante</div>
    </div>
</div>
<p style="font-size: 12px; color: #6b7280; margin-top: 8px;">Esquema ilustrativo de la interfaz; los productos y valores son ficticios.</p>

## 2. Comportamiento del lector de códigos de barras

La mayoría de los lectores USB funcionan como dispositivos de entrada de teclado.

Esto nos simplifica mucho la implementación.

El funcionamiento será:

1. Al ingresar a la pantalla, el cursor queda automáticamente en el campo de código de barras.
2. El cobrador pasa el producto por el lector.
3. El lector escribe el código numérico.
4. Al terminar, envía Enter.
5. JavaScript detecta Enter y consulta al backend.
6. El backend busca el producto en PostgreSQL.
7. Si existe y está habilitado para la venta, se agrega al detalle.
8. El campo vuelve a quedar enfocado para el siguiente producto.

Hay un comportamiento que considero importante: si se escanea nuevamente un producto que ya está en la lista, incrementamos su cantidad en lugar de agregar otra línea.

Por ejemplo:

* Primer escaneo: arroz, cantidad 1.
* Segundo escaneo: arroz, cantidad 2.
* Tercer escaneo: arroz, cantidad 3.

Así obtenemos una lista compacta y fácil de controlar.

## 3. Cómo organizaremos JavaScript y el backend

Propongo que cada responsabilidad quede bien delimitada.


<div style="border: 1px solid #d1d5db; border-radius: 10px; padding: 16px; font-family: Arial, sans-serif; max-width: 620px;">
    <div style="background-color: #f3f4f6; border: 1px solid #d1d5db; border-radius: 7px; padding: 14px; text-align: center;">
        <strong style="font-size: 16px;">Pantalla POS · HTML5</strong>
        <div style="font-size: 13px; color: #6b7280; margin-top: 5px;">Captura de códigos, detalle y pagos</div>
    </div>
    <div style="text-align: center; padding: 8px;">
        <span style="font-size: 22px; color: #6b7280;">&#8595;</span>
    </div>
    <div style="border: 1px solid #d1d5db; border-radius: 7px; padding: 14px; text-align: center;">
        <strong style="font-size: 16px;">JavaScript · sales.js</strong>
        <div style="font-size: 13px; color: #6b7280; margin-top: 5px;">Control del escáner, carrito, cantidades y totales</div>
    </div>
    <div style="text-align: center; padding: 8px;">
        <span style="font-size: 22px; color: #6b7280;">&#8595;</span>
    </div>
    <div style="border: 1px solid #d1d5db; border-radius: 7px; padding: 14px; text-align: center;">
        <strong style="font-size: 16px;">SalesController</strong>
        <div style="font-size: 13px; color: #6b7280; margin-top: 5px;">Endpoints HTTP y validación de solicitudes</div>
    </div>
    <div style="text-align: center; padding: 8px;">
        <span style="font-size: 22px; color: #6b7280;">&#8595;</span>
    </div>
    <div style="border: 1px solid #d1d5db; border-radius: 7px; padding: 14px; text-align: center;">
        <strong style="font-size: 16px;">SaleService</strong>
        <div style="font-size: 13px; color: #6b7280; margin-top: 5px;">Reglas comerciales y coordinación de operaciones</div>
    </div>
    <div style="text-align: center; padding: 8px;">
        <span style="font-size: 22px; color: #6b7280;">&#8595;</span>
    </div>
    <div style="border: 1px solid #d1d5db; border-radius: 7px; padding: 14px; text-align: center;">
        <strong style="font-size: 16px;">SaleRepository</strong>
        <div style="font-size: 13px; color: #6b7280; margin-top: 5px;">Persistencia, consultas y transacciones Npgsql</div>
    </div>
    <div style="text-align: center; padding: 8px;">
        <span style="font-size: 22px; color: #6b7280;">&#8595;</span>
    </div>
    <div style="background-color: #f3f4f6; border: 1px solid #d1d5db; border-radius: 7px; padding: 14px; text-align: center;">
        <strong style="font-size: 16px;">PostgreSQL 17</strong>
        <div style="font-size: 13px; color: #6b7280; margin-top: 7px;">sales · sale_items · sale_payments · stock_movements · products</div>
    </div>
</div>

Endpoints que propongo

| Método | Endpoint                     | Responsabilidad               |
|--------|------------------------------|-------------------------------|
| GET    | /api/products/barcode/{code} | Buscar producto por código    |
| POST   | /api/sales                   | Registrar y confirmar venta   |
| GET    | /api/sales/{id}              | Consultar venta               |
| GET    | /api/sales/{id}/receipt      | Obtener datos del comprobante |

El primer endpoint debe ser muy rápido, porque será ejecutado continuamente durante la lectura de productos.

También debemos contemplar:

* Código inexistente.
* Producto inactivo.
* Producto sin stock suficiente.
* Código repetido.
* Error de comunicación con el backend.
* Producto que ya está incluido en el detalle.

## 4. Qué sucede al confirmar la venta

Aquí quiero detenerme en una decisión importante de arquitectura.

Tenemos dos operaciones distintas:

1. Registrar la operación comercial en PostgreSQL.
2. Solicitar autorización fiscal a ARCA y obtener el CAE.

No debemos mantener abierta una transacción PostgreSQL mientras esperamos una respuesta de ARCA. Son operaciones independientes y tienen mecanismos de recuperación diferentes.

Propongo que el servicio de ventas coordine este proceso:

1. Validar productos, cantidades, precios y medios de pago.
2. Preparar la información fiscal del comprobante.
3. Solicitar autorización a ARCA.
4. Cuando se obtiene la autorización, registrar la venta como ISSUED, guardar el CAE y su vencimiento, registrar los detalles y pagos y descontar el stock, todo dentro de una transacción PostgreSQL.
5. Si falla la persistencia después de obtener el CAE, conservar la información necesaria para recuperar y conciliar esa operación, sin solicitar otra autorización a ciegas.

Para que esto sea seguro, tendremos que diseñar también la idempotencia de las solicitudes y la recuperación de operaciones pendientes.

Una precisión importante: ISSUED debe significar que el comprobante fue efectivamente autorizado por ARCA, no simplemente que el cobrador pulsó el botón de confirmar.

Así evitamos que una venta figure como facturada sin tener autorización fiscal.

## 5. Orden de implementación

Propongo avanzar en estas etapas:

1. Búsqueda por código de barras: incorporar o verificar el campo correspondiente en products, crear su índice y desarrollar el endpoint.
2. Pantalla POS: implementar el ingreso continuo, el detalle de productos, la modificación de cantidades y la eliminación de líneas.
3. Cálculo de importes: aplicar precios, descuentos e IVA utilizando los datos fiscales de los productos.
4. Medios de pago: efectivo, transferencias y otros medios que definamos, permitiendo eventualmente pagos combinados.
5. Confirmación: implementar el servicio de ventas, la reserva de stock, la autorización ARCA y la persistencia transaccional.
6. Comprobante: mostrar e imprimir la factura autorizada, incluyendo CAE y vencimiento.
6. Antes de escribir código: revisemos las tablas existentes

Recuento de tablas de bases de datos involucradas:

~~~text
\d+ public.products
                                                                    Tabla «public.products»
    Columna     |           Tipo           | Ordenamiento | Nulable  |         Por omisión          | Almacenamiento | Compresión | Estadísticas | Descripción 
----------------+--------------------------+--------------+----------+------------------------------+----------------+------------+--------------+-------------
 id             | bigint                   |              | not null | generated always as identity | plain          |            |              | 
 category_id    | bigint                   |              |          |                              | plain          |            |              | 
 code           | character varying(40)    |              | not null |                              | extended       |            |              | 
 barcode        | character varying(50)    |              |          |                              | extended       |            |              | 
 name           | character varying(150)   |              | not null |                              | extended       |            |              | 
 description    | character varying(300)   |              |          |                              | extended       |            |              | 
 unit           | character varying(20)    |              | not null | 'unidad'::character varying  | extended       |            |              | 
 purchase_price | numeric(14,4)            |              | not null | 0                            | main           |            |              | 
 sale_price     | numeric(14,4)            |              | not null | 0                            | main           |            |              | 
 stock          | numeric(14,3)            |              | not null | 0                            | main           |            |              | 
 min_stock      | numeric(14,3)            |              | not null | 0                            | main           |            |              | 
 active         | boolean                  |              | not null | true                         | plain          |            |              | 
 created_at     | timestamp with time zone |              | not null | CURRENT_TIMESTAMP            | plain          |            |              | 
 vat_rate       | numeric(5,2)             |              | not null | 21                           | main           |            |              | 
 vat_category   | character varying(15)    |              | not null | 'TAXED'::character varying   | extended       |            |              | 
Índices:
    "products_pkey" PRIMARY KEY, btree (id)
    "idx_products_category" btree (category_id)
    "idx_products_name" btree (name)
    "products_barcode_key" UNIQUE CONSTRAINT, btree (barcode)
    "products_code_key" UNIQUE CONSTRAINT, btree (code)
Restricciones CHECK:
    "chk_products_code_not_empty" CHECK (btrim(code::text) <> ''::text)
    "chk_products_min_stock" CHECK (min_stock >= 0::numeric)
    "chk_products_purchase_price" CHECK (purchase_price >= 0::numeric)
    "chk_products_sale_price" CHECK (sale_price >= 0::numeric)
    "chk_products_stock" CHECK (stock >= 0::numeric)
    "chk_products_vat_category" CHECK (vat_category::text = ANY (ARRAY['TAXED'::character varying, 'EXEMPT'::character varying, 'NOT_TAXED'::character varying]::text[]))
    "chk_products_vat_exemption" CHECK (vat_category::text = 'TAXED'::text OR vat_rate = 0::numeric)
    "chk_products_vat_rate" CHECK (vat_rate = ANY (ARRAY[0::numeric, 2.5, 5::numeric, 10.5, 21::numeric, 27::numeric]))
Restricciones de llave foránea:
    "products_category_id_fkey" FOREIGN KEY (category_id) REFERENCES categories(id)
Referenciada por:
    TABLE "price_history" CONSTRAINT "price_history_product_id_fkey" FOREIGN KEY (product_id) REFERENCES products(id)
    TABLE "purchase_items" CONSTRAINT "purchase_items_product_id_fkey" FOREIGN KEY (product_id) REFERENCES products(id)
    TABLE "sale_items" CONSTRAINT "sale_items_product_id_fkey" FOREIGN KEY (product_id) REFERENCES products(id)
    TABLE "stock_movements" CONSTRAINT "stock_movements_product_id_fkey" FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE RESTRICT
Método de acceso: heap

\d+ public.sales
                                                                          Tabla «public.sales»
         Columna          |           Tipo           | Ordenamiento | Nulable  |         Por omisión          | Almacenamiento | Compresión | Estadísticas | Descripción 
--------------------------+--------------------------+--------------+----------+------------------------------+----------------+------------+--------------+-------------
 id                       | bigint                   |              | not null | generated always as identity | plain          |            |              | 
 customer_id              | bigint                   |              |          |                              | plain          |            |              | 
 user_id                  | bigint                   |              | not null |                              | plain          |            |              | 
 cash_session_id          | bigint                   |              |          |                              | plain          |            |              | 
 customer_name            | character varying(150)   |              | not null |                              | extended       |            |              | 
 customer_document_type   | smallint                 |              |          |                              | plain          |            |              | 
 customer_document_number | character varying(20)    |              |          |                              | extended       |            |              | 
 customer_tax_condition   | character varying(50)    |              |          |                              | extended       |            |              | 
 customer_address         | character varying(200)   |              |          |                              | extended       |            |              | 
 sale_type                | smallint                 |              | not null |                              | plain          |            |              | 
 point_of_sale            | smallint                 |              | not null |                              | plain          |            |              | 
 sale_number              | bigint                   |              |          |                              | plain          |            |              | 
 issue_date               | timestamp with time zone |              | not null | CURRENT_TIMESTAMP            | plain          |            |              | 
 status                   | character varying(20)    |              | not null | 'DRAFT'::character varying   | extended       |            |              | 
 arca_status              | character varying(20)    |              | not null | 'PENDING'::character varying | extended       |            |              | 
 cae                      | character varying(14)    |              |          |                              | extended       |            |              | 
 cae_expiration           | date                     |              |          |                              | plain          |            |              | 
 arca_response            | jsonb                    |              |          |                              | extended       |            |              | 
 related_sale_id          | bigint                   |              |          |                              | plain          |            |              | 
 subtotal                 | numeric(14,2)            |              | not null | 0                            | main           |            |              | 
 discount_total           | numeric(14,2)            |              | not null | 0                            | main           |            |              | 
 vat_total                | numeric(14,2)            |              | not null | 0                            | main           |            |              | 
 other_taxes              | numeric(14,2)            |              | not null | 0                            | main           |            |              | 
 total                    | numeric(14,2)            |              | not null | 0                            | main           |            |              | 
 created_at               | timestamp with time zone |              | not null | CURRENT_TIMESTAMP            | plain          |            |              | 
Índices:
    "sales_pkey" PRIMARY KEY, btree (id)
    "idx_sales_customer" btree (customer_id)
    "idx_sales_issue_date" btree (issue_date DESC)
    "idx_sales_status" btree (status)
    "uq_sales_arca_number" UNIQUE, btree (point_of_sale, sale_type, sale_number) WHERE sale_number IS NOT NULL
Restricciones CHECK:
    "chk_sales_amounts" CHECK (subtotal >= 0::numeric AND discount_total >= 0::numeric AND discount_total <= subtotal AND vat_total >= 0::numeric AND other_taxes >= 0::numeric AND total >= 0::numeric AND total = (subtotal - discount_total + vat_total + other_taxes))
    "chk_sales_arca_status" CHECK (arca_status::text = ANY (ARRAY['PENDING'::character varying, 'APPROVED'::character varying, 'REJECTED'::character varying, 'ERROR'::character varying, 'NOT_REQUIRED'::character varying]::text[]))
    "chk_sales_cae" CHECK (arca_status::text <> 'APPROVED'::text OR cae IS NOT NULL AND cae_expiration IS NOT NULL AND sale_number IS NOT NULL)
    "chk_sales_number" CHECK (sale_number IS NULL OR sale_number > 0)
    "chk_sales_point_of_sale" CHECK (point_of_sale >= 1 AND point_of_sale <= 99998)
    "chk_sales_status" CHECK (status::text = ANY (ARRAY['DRAFT'::character varying, 'ISSUED'::character varying, 'CANCELLED'::character varying]::text[]))
    "chk_sales_type" CHECK (sale_type >= 1 AND sale_type <= 99)
Restricciones de llave foránea:
    "sales_cash_session_id_fkey" FOREIGN KEY (cash_session_id) REFERENCES cash_sessions(id) ON DELETE RESTRICT
    "sales_customer_id_fkey" FOREIGN KEY (customer_id) REFERENCES customers(id) ON DELETE RESTRICT
    "sales_related_sale_id_fkey" FOREIGN KEY (related_sale_id) REFERENCES sales(id) ON DELETE RESTRICT
    "sales_user_id_fkey" FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE RESTRICT
Referenciada por:
    TABLE "sale_items" CONSTRAINT "sale_items_sale_id_fkey" FOREIGN KEY (sale_id) REFERENCES sales(id) ON DELETE RESTRICT
    TABLE "sale_payments" CONSTRAINT "sale_payments_sale_id_fkey" FOREIGN KEY (sale_id) REFERENCES sales(id) ON DELETE RESTRICT
    TABLE "sales" CONSTRAINT "sales_related_sale_id_fkey" FOREIGN KEY (related_sale_id) REFERENCES sales(id) ON DELETE RESTRICT
    TABLE "stock_movements" CONSTRAINT "stock_movements_sale_id_fkey" FOREIGN KEY (sale_id) REFERENCES sales(id) ON DELETE RESTRICT
Método de acceso: heap

\d+ public.sale_items
                                                                  Tabla «public.sale_items»
     Columna     |          Tipo          | Ordenamiento | Nulable  |         Por omisión          | Almacenamiento | Compresión | Estadísticas | Descripción 
-----------------+------------------------+--------------+----------+------------------------------+----------------+------------+--------------+-------------
 id              | bigint                 |              | not null | generated always as identity | plain          |            |              | 
 sale_id         | bigint                 |              | not null |                              | plain          |            |              | 
 product_id      | bigint                 |              | not null |                              | plain          |            |              | 
 quantity        | numeric(14,3)          |              | not null |                              | main           |            |              | 
 unit_price      | numeric(14,4)          |              | not null |                              | main           |            |              | 
 discount_amount | numeric(14,2)          |              | not null | 0                            | main           |            |              | 
 subtotal        | numeric(14,2)          |              | not null |                              | main           |            |              | 
 product_code    | character varying(40)  |              | not null |                              | extended       |            |              | 
 description     | character varying(300) |              | not null |                              | extended       |            |              | 
 unit            | character varying(20)  |              | not null |                              | extended       |            |              | 
 net_amount      | numeric(14,2)          |              | not null |                              | main           |            |              | 
 vat_rate        | numeric(5,2)           |              | not null |                              | main           |            |              | 
 vat_category    | character varying(15)  |              | not null |                              | extended       |            |              | 
 vat_amount      | numeric(14,2)          |              | not null |                              | main           |            |              | 
 total           | numeric(14,2)          |              | not null |                              | main           |            |              | 
 gross_subtotal  | numeric(14,2)          |              | not null |                              | main           |            |              | 
Índices:
    "sale_items_pkey" PRIMARY KEY, btree (id)
    "idx_sale_items_product" btree (product_id)
    "idx_sale_items_sale" btree (sale_id)
Restricciones CHECK:
    "chk_sale_items_amounts" CHECK (net_amount = (subtotal - discount_amount) AND vat_amount = round(net_amount * vat_rate / 100::numeric, 2) AND total = (net_amount + vat_amount))
    "chk_sale_items_discount" CHECK (discount_amount >= 0::numeric AND discount_amount <= subtotal)
    "chk_sale_items_price" CHECK (unit_price >= 0::numeric)
    "chk_sale_items_quantity" CHECK (quantity > 0::numeric)
    "chk_sale_items_vat_category" CHECK (vat_category::text = ANY (ARRAY['TAXED'::character varying, 'EXEMPT'::character varying, 'NOT_TAXED'::character varying]::text[]))
    "chk_sale_items_vat_exemption" CHECK (vat_category::text = 'TAXED'::text OR vat_rate = 0::numeric)
    "chk_sale_items_vat_rate" CHECK (vat_rate = ANY (ARRAY[0::numeric, 2.5, 5::numeric, 10.5, 21::numeric, 27::numeric]))
Restricciones de llave foránea:
    "sale_items_product_id_fkey" FOREIGN KEY (product_id) REFERENCES products(id)
    "sale_items_sale_id_fkey" FOREIGN KEY (sale_id) REFERENCES sales(id) ON DELETE RESTRICT
Método de acceso: heap

\d+ public.sale_payments
                                                                  Tabla «public.sale_payments»
     Columna     |           Tipo           | Ordenamiento | Nulable  |         Por omisión          | Almacenamiento | Compresión | Estadísticas | Descripción 
-----------------+--------------------------+--------------+----------+------------------------------+----------------+------------+--------------+-------------
 id              | bigint                   |              | not null | generated always as identity | plain          |            |              | 
 sale_id         | bigint                   |              | not null |                              | plain          |            |              | 
 payment_method  | character varying(20)    |              | not null |                              | extended       |            |              | 
 amount          | numeric(14,2)            |              | not null |                              | main           |            |              | 
 payment_date    | timestamp with time zone |              | not null | CURRENT_TIMESTAMP            | plain          |            |              | 
 cash_session_id | bigint                   |              |          |                              | plain          |            |              | 
 reference       | character varying(100)   |              |          |                              | extended       |            |              | 
 user_id         | bigint                   |              | not null |                              | plain          |            |              | 
Índices:
    "sale_payments_pkey" PRIMARY KEY, btree (id)
    "idx_sale_payments_sale" btree (sale_id)
Restricciones CHECK:
    "chk_sale_payments_amount" CHECK (amount > 0::numeric)
    "chk_sale_payments_method" CHECK (payment_method::text = ANY (ARRAY['CASH'::character varying, 'DEBIT_CARD'::character varying, 'CREDIT_CARD'::character varying, 'TRANSFER'::character varying, 'OTHER'::character varying]::text[]))
Restricciones de llave foránea:
    "sale_payments_cash_session_id_fkey" FOREIGN KEY (cash_session_id) REFERENCES cash_sessions(id) ON DELETE RESTRICT
    "sale_payments_sale_id_fkey" FOREIGN KEY (sale_id) REFERENCES sales(id) ON DELETE RESTRICT
    "sale_payments_user_id_fkey" FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE RESTRICT
Método de acceso: heap

\d+ public.stock_movements
                                                                Tabla «public.stock_movements»
    Columna    |           Tipo           | Ordenamiento | Nulable  |         Por omisión          | Almacenamiento | Compresión | Estadísticas | Descripción 
---------------+--------------------------+--------------+----------+------------------------------+----------------+------------+--------------+-------------
 id            | bigint                   |              | not null | generated always as identity | plain          |            |              | 
 product_id    | bigint                   |              | not null |                              | plain          |            |              | 
 user_id       | bigint                   |              | not null |                              | plain          |            |              | 
 movement_date | timestamp with time zone |              | not null | CURRENT_TIMESTAMP            | plain          |            |              | 
 movement_type | character varying(20)    |              | not null |                              | extended       |            |              | 
 quantity      | numeric(14,3)            |              | not null |                              | main           |            |              | 
 purchase_id   | bigint                   |              |          |                              | plain          |            |              | 
 description   | character varying(250)   |              |          |                              | extended       |            |              | 
 sale_id       | bigint                   |              |          |                              | plain          |            |              | 
 direction     | character varying(3)     |              |          |                              | extended       |            |              | 
Índices:
    "stock_movements_pkey" PRIMARY KEY, btree (id)
    "idx_stock_movements_product" btree (product_id, movement_date)
    "idx_stock_movements_purchase" btree (purchase_id) WHERE purchase_id IS NOT NULL
    "idx_stock_movements_sale" btree (sale_id) WHERE sale_id IS NOT NULL
Restricciones CHECK:
    "chk_stock_movement_direction" CHECK (direction::text = ANY (ARRAY['IN'::character varying, 'OUT'::character varying]::text[]))
    "chk_stock_movement_origin" CHECK (movement_type::text = 'PURCHASE'::text AND purchase_id IS NOT NULL AND sale_id IS NULL AND direction::text = 'IN'::text OR movement_type::text = 'SALE'::text AND sale_id IS NOT NULL AND purchase_id IS NULL AND direction::text = 'OUT'::text OR movement_type::text = 'ADJUSTMENT'::text AND sale_id IS NULL AND purchase_id IS NULL OR movement_type::text = 'RETURN'::text AND (sale_id IS NOT NULL AND purchase_id IS NULL AND direction::text = 'IN'::text OR purchase_id IS NOT NULL AND sale_id IS NULL AND direction::text = 'OUT'::text) OR movement_type::text = 'CANCELLATION'::text AND (sale_id IS NOT NULL AND purchase_id IS NULL AND direction::text = 'IN'::text OR purchase_id IS NOT NULL AND sale_id IS NULL AND direction::text = 'OUT'::text))
    "chk_stock_movement_quantity" CHECK (quantity > 0::numeric)
    "chk_stock_movement_type" CHECK (movement_type::text = ANY (ARRAY['PURCHASE'::character varying, 'SALE'::character varying, 'ADJUSTMENT'::character varying, 'RETURN'::character varying, 'CANCELLATION'::character varying]::text[]))
Restricciones de llave foránea:
    "stock_movements_product_id_fkey" FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE RESTRICT
    "stock_movements_purchase_id_fkey" FOREIGN KEY (purchase_id) REFERENCES purchases(id) ON DELETE RESTRICT
    "stock_movements_sale_id_fkey" FOREIGN KEY (sale_id) REFERENCES sales(id) ON DELETE RESTRICT
    "stock_movements_user_id_fkey" FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE RESTRICT
Método de acceso: heap

\d+ public.cash_sessions
                                                                  Tabla «public.cash_sessions»
     Columna      |           Tipo           | Ordenamiento | Nulable  |         Por omisión          | Almacenamiento | Compresión | Estadísticas | Descripción 
------------------+--------------------------+--------------+----------+------------------------------+----------------+------------+--------------+-------------
 id               | bigint                   |              | not null | generated always as identity | plain          |            |              | 
 cash_register_id | bigint                   |              | not null |                              | plain          |            |              | 
 opened_by        | bigint                   |              | not null |                              | plain          |            |              | 
 closed_by        | bigint                   |              |          |                              | plain          |            |              | 
 opened_at        | timestamp with time zone |              | not null | CURRENT_TIMESTAMP            | plain          |            |              | 
 closed_at        | timestamp with time zone |              |          |                              | plain          |            |              | 
 opening_amount   | numeric(14,2)            |              | not null | 0                            | main           |            |              | 
 closing_amount   | numeric(14,2)            |              |          |                              | main           |            |              | 
 status           | character varying(15)    |              | not null | 'OPEN'::character varying    | extended       |            |              | 
Índices:
    "cash_sessions_pkey" PRIMARY KEY, btree (id)
    "uq_cash_sessions_open" UNIQUE, btree (cash_register_id) WHERE status::text = 'OPEN'::text
Restricciones CHECK:
    "chk_cash_sessions_amount" CHECK (opening_amount >= 0::numeric)
    "chk_cash_sessions_status" CHECK (status::text = ANY (ARRAY['OPEN'::character varying, 'CLOSED'::character varying]::text[]))
Restricciones de llave foránea:
    "cash_sessions_cash_register_id_fkey" FOREIGN KEY (cash_register_id) REFERENCES cash_register(id)
    "cash_sessions_closed_by_fkey" FOREIGN KEY (closed_by) REFERENCES users(id)
    "cash_sessions_opened_by_fkey" FOREIGN KEY (opened_by) REFERENCES users(id)
Referenciada por:
    TABLE "sale_payments" CONSTRAINT "sale_payments_cash_session_id_fkey" FOREIGN KEY (cash_session_id) REFERENCES cash_sessions(id) ON DELETE RESTRICT
    TABLE "sales" CONSTRAINT "sales_cash_session_id_fkey" FOREIGN KEY (cash_session_id) REFERENCES cash_sessions(id) ON DELETE RESTRICT
Método de acceso: heap

\d+ public.arca_configuration
                                                             Tabla «public.arca_configuration»
    Columna    |         Tipo          | Ordenamiento | Nulable  |         Por omisión          | Almacenamiento | Compresión | Estadísticas | Descripción 
---------------+-----------------------+--------------+----------+------------------------------+----------------+------------+--------------+-------------
 id            | bigint                |              | not null | generated always as identity | plain          |            |              | 
 environment   | character varying(15) |              | not null |                              | extended       |            |              | 
 cuit          | character varying(11) |              | not null |                              | extended       |            |              | 
 point_of_sale | smallint              |              | not null |                              | plain          |            |              | 
 invoice_type  | smallint              |              | not null |                              | plain          |            |              | 
 active        | boolean               |              | not null | true                         | plain          |            |              | 
Índices:
    "arca_configuration_pkey" PRIMARY KEY, btree (id)
Restricciones CHECK:
    "chk_arca_environment" CHECK (environment::text = ANY (ARRAY['HOMOLOGATION'::character varying, 'PRODUCTION'::character varying]::text[]))
    "chk_arca_point_of_sale" CHECK (point_of_sale > 0)
Método de acceso: heap
~~~

Mi primera meta será conseguir que el cobrador pueda pasar diez, veinte o cien productos consecutivamente por el lector, sin interrumpir el flujo de trabajo.

Después construiremos sobre esa base la confirmación fiscal y comercial, cuidando especialmente la integridad de la información.

Vamos a procurar que esta pantalla sea rápida para quien la utiliza, pero rigurosa en todo lo que sucede detrás.

## Análisis de base da datos

Conclusiones:

1. products ya tiene barcode, con restricción UNIQUE e índice. No necesitamos agregar otro índice.
2. sales ya contempla DRAFT, ISSUED y CANCELLED.
3. sale_items conserva una descripción histórica del producto, precio, descuento e información de IVA. Esto es correcto para evitar que modificaciones posteriores del catálogo alteren facturas anteriores.
4. sale_payments admite pagos combinados.
5. stock_movements permite identificar los movimientos asociados a cada venta.
6. cash_sessions permite relacionar la operación con la caja abierta.
7. arca_configuration contiene los datos básicos de configuración fiscal.

## 1. Una observación importante sobre el stock

La tabla products tiene:

~~~sql
stock numeric(14,3) NOT NULL DEFAULT 0
~~~

Y la tabla stock_movements registra los movimientos de inventario.

Mi propuesta es que, al confirmar una venta:

* Se compruebe el stock disponible.
* Se descuente la cantidad vendida de products.stock.
* Se registre un movimiento SALE, con dirección OUT.
* Se relacione ese movimiento con sales.id.

Las tres operaciones deben ejecutarse dentro de la misma transacción PostgreSQL.

También utilizaremos bloqueos de filas para evitar que dos operaciones simultáneas vendan las mismas unidades disponibles.

## 2. Primera implementación: búsqueda por código de barras

Antes de implementar toda la pantalla POS, vamos a desarrollar el endpoint que permitirá consultar cada producto.

Propongo:

~~~http
GET /api/products/barcode/{code}
~~~

El resultado debería contener:

| Campo        | Origen                |
|--------------|-----------------------|
| id           | products.id           |
| code         | products.code         |
| barcode      | products.barcode      |
| name         | products.name         |
| unit         | products.unit         |
| sale_price   | products.sale_price   |
| stock        | products.stock        |
| vat_rate     | products.vat_rate     |
| vat_category | products.vat_category |

La consulta SQL inicial sería:

~~~sql
SELECT
    id,
    code,
    barcode,
    name,
    unit,
    sale_price,
    stock,
    vat_rate,
    vat_category
FROM products
WHERE barcode = @barcode
  AND active = TRUE;
~~~

No necesitamos consultar toda la tabla ni implementar paginación: el código de barras tiene un índice UNIQUE.

## 3. Una decisión que quiero tomar antes de avanzar

En el esquema actual, products.stock permite cantidades decimales y products.unit admite distintas unidades.

Esto es importante para un comercio de alimentos.

Por ejemplo:

* Un paquete de arroz se vende por unidad.
* Un producto fraccionado puede venderse por kilogramo.
* Un producto líquido puede comercializarse por litro.

Por eso, no debemos asumir que todas las cantidades serán enteras.

Mi propuesta es conservar numeric(14,3) para las cantidades, tanto en el detalle de ventas como en los movimientos de inventario.

## 4. Comencemos por el backend

Para mantener la arquitectura que venimos utilizando, implementaremos:

1. DTO de respuesta del producto.
2. Método GetByBarcodeAsync en IProductRepository.
3. Implementación en ProductRepository.
4. Método correspondiente en ProductService.
5. Endpoint en ProductsController.

Así reutilizamos el módulo de productos que ya funciona, sin crear un segundo sistema de acceso a los mismos datos.

El primer objetivo será conseguir que cada lectura del escáner encuentre el producto y devuelva sus datos. Después construiremos el carrito de ventas sobre esa funcionalidad.

Me parece el orden más seguro: primero resolvemos la consulta individual, la probamos y luego incorporamos el flujo continuo de escaneo.

# Endpoint GET /api/products/barcode/{code}

1. ¿corresponde a la capa de presentación de la aplicación?
2. ¿debería ser otra aplicación independiente que consulta también a PostgreSQL?
3. ¿puede estar en la misma aplicación del backend actual?

El endpoint GET /api/products/barcode/{code} puede y, en nuestra arquitectura actual, debe estar dentro de la misma aplicación backend que ya desarrollamos.

No necesitamos crear otra aplicación independiente ni establecer otra conexión a PostgreSQL.

Vamos a distinguir tres conceptos que son importantes para comprender la arquitectura.

## 1. ¿A qué capa pertenece el endpoint?

El endpoint pertenece a la capa de presentación, concretamente a la interfaz HTTP del backend.

En nuestra arquitectura tenemos:

| Capa              | Componente            | Responsabilidad                                |
|-------------------|-----------------------|------------------------------------------------|
| Presentación      | HTML, CSS, JavaScript | Interacción con el cobrador                    |
| Presentación HTTP | ProductsController    | Recibir solicitudes HTTP y devolver respuestas |
| Aplicación        | ProductService        | Aplicar reglas y coordinar operaciones         |
| Acceso a datos    | ProductRepository     | Consultar PostgreSQL                           |
| Persistencia      | PostgreSQL            | Almacenar los datos                            |

Una aclaración: el controlador es la interfaz HTTP del backend. No es la interfaz visual que utiliza el cobrador, aunque ambos formen parte de la presentación en sentido amplio.

## 2. ¿Necesitamos otra aplicación independiente?

No. Sería innecesariamente complejo.

Actualmente tenemos esta estructura:


<div style="display: flex; flex-direction: column; gap: 16px; padding: 20px; font-family: Arial, sans-serif; color: #333;">
    <div style="border: 1px solid #b8c9d9; border-radius: 8px; padding: 16px; text-align: center; background-color: #f3f7fb;">
        <h3 style="margin: 0 0 10px 0; color: #245580;">Frontend</h3>
        <p style="margin: 0;">HTML5 · CSS3 · JavaScript</p>
        <p style="margin: 6px 0 0 0; font-size: 14px; color: #555;">localhost:5080 (servido por el backend)</p>
    </div>
    <div style="text-align: center; font-weight: bold; color: #555;">HTTP / JSON<div style="font-size: 22px;">↓</div></div>
    <div style="border: 1px solid #9bb9a2; border-radius: 8px; padding: 16px; background-color: #f3f8f4;">
        <h3 style="margin: 0 0 4px 0; text-align: center; color: #28613a;">Backend · Comercio.Api</h3>
        <p style="margin: 0 0 16px 0; text-align: center; font-size: 14px;">Una sola aplicación .NET 10</p>
        <div style="display: flex; flex-direction: column; gap: 10px;">
            <div style="padding: 12px; border: 1px solid #c5d8c9; border-radius: 6px; background-color: #ffffff; text-align: center;">
                <strong style="display: block; margin-bottom: 6px;">Controllers</strong>
                <span>ProductsController · SalesController</span>
            </div>
            <div style="padding: 12px; border: 1px solid #c5d8c9; border-radius: 6px; background-color: #ffffff; text-align: center;">
                <strong style="display: block; margin-bottom: 6px;">Services</strong>
                <span>ProductService · SaleService</span>
            </div>
            <div style="padding: 12px; border: 1px solid #c5d8c9; border-radius: 6px; background-color: #ffffff; text-align: center;">
                <strong style="display: block; margin-bottom: 6px;">Repositories</strong>
                <span>ProductRepository · SaleRepository</span>
                <p style="margin: 6px 0 0 0; font-size: 14px; color: #555;">Npgsql</p>
            </div>
        </div>
    </div>
    <div style="text-align: center; font-size: 22px; color: #555;">↓</div>
    <div style="border: 1px solid #c8b78e; border-radius: 8px; padding: 16px; text-align: center; background-color: #fbf8ef;">
        <h3 style="margin: 0 0 8px 0; color: #795d20;">PostgreSQL 17</h3>
        <p style="margin: 0; font-weight: bold;">Una base de datos compartida</p>
    </div>
</div>

La aplicación Comercio.Api ya tiene todo lo necesario para atender las solicitudes de productos y ventas.

El módulo de facturación será otra funcionalidad de esa misma aplicación, no otro backend.

## 3. ¿Cómo funcionará la búsqueda?

Cuando el cobrador escanee un producto, JavaScript realizará esta solicitud:

~~~cs
const response = await fetch(
    `/api/products/barcode/${encodeURIComponent(barcode)}`
);

if (!response.ok) {
    throw new Error(`Error HTTP ${response.status}`);
}

const product = await response.json();
~~~

El recorrido será:

1. sales.js recibe el código de barras.
2. Envía una solicitud HTTP a ProductsController.
3. ProductsController llama a ProductService.
4. ProductService solicita la búsqueda a ProductRepository.
5. ProductRepository consulta PostgreSQL mediante Npgsql.
6. El resultado vuelve hasta JavaScript en formato JSON.
7. JavaScript incorpora el producto al detalle de la venta.

Es importante que JavaScript no acceda directamente a PostgreSQL. Todas las consultas deben pasar por el backend.

## 4. ¿Por qué conviene mantener esta arquitectura?

Hay tres ventajas importantes:

* **Reutilización**: productos, ventas y compras utilizan los mismos datos y reglas de negocio.
* **Seguridad**: las credenciales de PostgreSQL permanecen exclusivamente en el servidor.
* **Consistencia**: podemos controlar los precios, impuestos, stock y permisos desde un único backend.

Además, evitamos mantener dos aplicaciones, dos configuraciones y potencialmente dos mecanismos de acceso a la base de datos.

## 5. Mi recomendación

Mantengamos nuestra solución actual:

* Una aplicación frontend.
* Una aplicación backend .NET 10.
* Una base de datos PostgreSQL 17.
* Separación interna mediante controladores, servicios y repositorios.

Más adelante, si el sistema crece considerablemente, podremos evaluar separar determinados servicios. Pero hacerlo ahora no aportaría beneficios suficientes.

Una buena arquitectura no consiste en multiplicar aplicaciones, sino en separar correctamente las responsabilidades.

Y este es precisamente el criterio que quiero que mantengamos durante el desarrollo de Comercio Gestión Comercial.

# Implementación

¿Cómo y en cuáles archivos fuentes C# con extensión "cs", implementamos el código NET 10.0 para el Endpoin "GET /api/products/barcode/{code}"?

Implementaremos el endpoint GET /api/products/barcode/{code} dentro de la aplicación existente Comercio.Api, respetando la arquitectura que ya utilizamos para el ABM de productos.

No necesitamos crear otro proyecto .NET ni otro controlador. Vamos a incorporar el nuevo comportamiento en las capas existentes.

## 1. Archivos C# que debemos modificar

La implementación requiere modificar cinco archivos:

<main style="width: 100%; max-width: 780px; border: 1px solid #e2e8f0; border-radius: 12px; padding: 20px; display: flex; flex-direction: column; align-items: center; gap: 10px; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #ffffff; box-sizing: border-box;">
  <section style="width: 100%; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #ebf2fa; box-sizing: border-box;">
    <h2 style="margin: 0 0 4px 0; font-size: 16px; font-weight: 700; color: #0f172a;">Frontend · JavaScript</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">Escáner de código de barras</p>
  </section>
  <span style="color: #334155; font-size: 14px; line-height: 1; user-select: none;">↓</span>
  <section style="width: 100%; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #ebf2fa; box-sizing: border-box;">
    <h2 style="margin: 0 0 4px 0; font-size: 16px; font-weight: 700; color: #0f172a;">ProductsController.cs</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">GET /api/products/barcode/</p>
  </section>
  <span style="color: #334155; font-size: 14px; line-height: 1; user-select: none;">↓</span>
  <section style="width: 100%; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #e6f4ea; box-sizing: border-box;">
    <h2 style="margin: 0 0 4px 0; font-size: 16px; font-weight: 700; color: #0f172a;">ProductService.cs</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">Validación y coordinación</p>
  </section>
  <span style="color: #334155; font-size: 14px; line-height: 1; user-select: none;">↓</span>
  <section style="width: 100%; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #eff1f5; box-sizing: border-box;">
    <h2 style="margin: 0 0 4px 0; font-size: 16px; font-weight: 700; color: #0f172a;">IProductRepository.cs</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">Contrato de persistencia</p>
  </section>
  <span style="color: #334155; font-size: 14px; line-height: 1; user-select: none;">↓</span>
  <section style="width: 100%; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #eff1f5; box-sizing: border-box;">
    <h2 style="margin: 0 0 4px 0; font-size: 16px; font-weight: 700; color: #0f172a;">ProductRepository.cs</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">Consulta SQL mediante Npgsql</p>
  </section>
  <span style="color: #334155; font-size: 14px; line-height: 1; user-select: none;">↓</span>
  <section style="width: 100%; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #fdefd8; box-sizing: border-box;">
    <h2 style="margin: 0 0 4px 0; font-size: 16px; font-weight: 700; color: #0f172a;">PostgreSQL 17 · products</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">Recuperación del producto</p>
  </section>
</main>

## 2. Cómo se comunicará cada capa

Frontend · JavaScript

Escáner de código de barras

ProductsController.cs

GET /api/products/barcode/

ProductService.cs

Validación y coordinación

IProductRepository.cs

Contrato de persistencia

ProductRepository.cs

Consulta SQL mediante Npgsql

PostgreSQL 17 · products

Recuperación del producto

## 3. Consulta SQL que utilizaremos

La consulta aprovechará el índice UNIQUE que ya existe sobre la columna barcode de products.

~~~sql
SELECT
    id,
    code,
    barcode,
    name,
    unit,
    sale_price,
    stock,
    vat_rate,
    vat_category
FROM products
WHERE barcode = @barcode
  AND active = TRUE;
~~~

De esta manera:

* Buscaremos por coincidencia exacta del código de barras.
* Solamente devolveremos productos activos.
* Obtendremos el precio de venta, el stock y los datos fiscales.
* No necesitaremos crear otro índice para esta consulta.

## 4. ¿Qué archivos no necesitamos modificar?

En principio, no modificaremos:

* Program.cs: si ya están registrados IProductRepository y ProductService en la inyección de dependencias.
* ProductRepository.cs en otras operaciones CRUD: conservaremos intactas las operaciones existentes.
* Las tablas de PostgreSQL: ya disponemos de la columna barcode y su índice UNIQUE.

## 5. Orden de implementación

Se trabajará en este orden:

1. Agregar la firma del método en IProductRepository.cs.
2. Implementar la consulta en ProductRepository.cs.
3. Incorporar el método en ProductService.cs.
4. Crear o adaptar el DTO de respuesta.
5. Agregar el endpoint en ProductsController.cs.
6. Probar el endpoint con un código de barras existente y otro inexistente.

# Codificación

## 1. IProductRepository.cs

Agregá esta declaración después de GetByIdAsync:

~~~cs
Task<Product?> GetByBarcodeAsync(
    string barcode,
    CancellationToken cancellationToken = default
);
~~~

El método devuelve Product? porque la búsqueda puede no encontrar ningún producto.

## 2. ProductRepository.cs

Agregá este método después de GetByIdAsync, antes de CreateAsync:

~~~cs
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
~~~

Observá que reutilizamos MapProduct(reader), que ya existe en tu clase.

También utilizamos @barcode como parámetro SQL, evitando concatenar directamente el valor recibido en la consulta.

## 3. ProductService.cs

Agregá este método después de GetByIdAsync:

~~~cs
    // --------------------------------------------------------
    // Obtener un producto por su código de barras
    // --------------------------------------------------------

    public Task<Product?> GetByBarcodeAsync(
        string barcode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(barcode))
        {
            throw new ArgumentException(
                "El código de barras es obligatorio.",
                nameof(barcode)
            );
        }

        return _repository.GetByBarcodeAsync(
            barcode.Trim(),
            cancellationToken
        );
    }
~~~

La validación se realiza en el Service porque es la capa que coordina las reglas de negocio.

## 4. IProductService.cs

Agregá la siguiente declaración a la interfaz:

~~~cs
Task<Product?> GetByBarcodeAsync(
    string barcode,
    CancellationToken cancellationToken = default
);
~~~

## 5. ProductsController.cs

Agregá este endpoint después del método GetById y antes de Create:

~~~cs
    // --------------------------------------------------------
    // GET /api/products/barcode/{code}
    // --------------------------------------------------------

    [HttpGet("barcode/{code}")]
    public async Task<ActionResult<Product>> GetByBarcode(
        string code,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return BadRequest(new
            {
                error = "El código de barras es obligatorio."
            });
        }

        var product = await _service.GetByBarcodeAsync(
            code,
            cancellationToken
        );

        if (product is null)
        {
            return NotFound(new
            {
                error = "No se encontró un producto activo con ese código de barras."
            });
        }

        return Ok(product);
    }
~~~

La ruta específica barcode/{code} no entra en conflicto con GET /api/products/{id:long}, porque esta última exige que el segmento sea numérico.

## 6. Resultado esperado

Cuando el lector de códigos de barras lea un producto, JavaScript podrá ejecutar:

~~~js
const response = await fetch(
    `/api/products/barcode/${encodeURIComponent(barcode)}`
);

if (response.status === 404) {
    // Producto inexistente o inactivo.
}

if (response.ok) {
    const product = await response.json();

    // Incorporar el producto a la venta.
}
~~~

Las respuestas HTTP serán:

| Situación                              | Respuesta       |
|----------------------------------------|-----------------|
| Producto encontrado y activo           | 200 OK          |
| Código inexistente o producto inactivo | 404 Not Found   |
| Código vacío                           | 400 Bad Request |

El JSON del producto incluirá los campos del modelo Product, entre ellos id, code, barcode, name, unit, salePrice, stock, vatRate y vatCategory.

## 7. Verificación de compilación

Después de modificar los archivos, ejecutá desde el directorio del proyecto:

~~~bash
dotnet build
~~~

Si compila correctamente, podremos probar el endpoint utilizando un código de barras que ya exista en PostgreSQL.

~~~bash
curl -X GET "https://www.luislopez.com.ar/comercioLu/api/products/barcode/7790070225023"
~~~

Nota: Dado que GET es el método por defecto en curl, también puedes omitir -X GET.

Opciones útiles para depurar o formatear

Si estás probando una API REST, estas banderas suelen facilitar la lectura del resultado:

• Ver encabezados HTTP y estado de respuesta (-i):

~~~bash
curl -X GET -i "https://www.luislopez.com.ar/comercioLu/api/products/barcode/7790070225023"
~~~

• Formatear la respuesta JSON (si tienes instalado el paquete jq):

~~~bash
/usr/bin/curl -X GET -k -s https://www.luislopez.com.ar/comercioLu/api/products/barcode/7790070225023 | /usr/bin/jp '@'
~~~

• Ignorar errores de certificado SSL (útil si estás probando un entorno local o con certificado autofirmado, usando -k):

~~~bash
curl -X GET -k "https://www.luislopez.com.ar/comercioLu/api/products/barcode/7790070225023"
~~~

• Seguir redirecciones HTTP (por ejemplo, de HTTP a HTTPS o rutas redirigidas, usando -L):

~~~bash
curl -X GET -L "https://www.luislopez.com.ar/comercioLu/api/products/barcode/7790070225023"
~~~

Una consideración para el siguiente paso: este endpoint solamente consulta el producto. No modifica el stock ni registra una venta. Es importante mantener esa separación: el descuento de stock corresponderá al proceso de confirmación de la venta.

El próximo paso será probar la consulta con un producto real y luego conectar el lector de códigos de barras con la pantalla POS.

# Pantalla POS (Point Of Sale)

## 1. Diseño de la pantalla POS

La pantalla debe estar pensada para trabajar principalmente con el lector de códigos de barras, sin necesidad de utilizar constantemente el mouse.

La distribuiría en cuatro sectores:

### A. Identificación y lectura de productos

* Campo de código de barras con foco automático.
* Lectura del código y búsqueda automática mediante nuestro endpoint.
* Incorporación inmediata del producto al detalle.
* Conservación del foco para la siguiente lectura.

### B. Detalle de la venta

| Producto               | Cantidad | Precio     | Importe    |
|------------------------|----------|------------|------------|
| Aceite Mezcla Cocinero | 1        | $ 3.663,33 | $ 3.663,33 |
Otros productos...

* Si se escanea nuevamente un producto, incrementamos su cantidad.
* Permitimos modificar cantidades y eliminar renglones.
* Mostramos el stock disponible.
* Controlamos que no se vendan cantidades superiores al stock.

### C. Totales

- Subtotal.
- Descuentos.
- IVA.
- Total de la operación.

### D. Cobro y confirmación

- Selección del medio de pago.
- Importe recibido.
- Cálculo del vuelto cuando corresponda.
- Botón para confirmar la venta.

## 2. Arquitectura que implementaremos

No necesitamos modificar la arquitectura existente.

<section style="width: 100%; max-width: 780px; border: 1px solid #e2e8f0; border-radius: 12px; padding: 16px; display: flex; flex-direction: column; align-items: center; gap: 10px; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #ffffff; box-sizing: border-box;">
  <article style="width: 100%; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #ebf0f9; box-sizing: border-box;">
    <h2 style="margin: 0; font-size: 16px; font-weight: 700; color: #0f172a;">Pantalla POS · HTML5 / CSS3</h2>
  </article>
  <span style="color: #475569; font-size: 14px; line-height: 1; user-select: none;">↓</span>
  <article style="width: 100%; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #ebf0f9; box-sizing: border-box;">
    <h2 style="margin: 0 0 4px 0; font-size: 16px; font-weight: 700; color: #0f172a;">JavaScript · sales.js</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">Lector · Carrito · Cantidades · Totales</p>
  </article>
  <span style="color: #475569; font-size: 14px; line-height: 1; user-select: none;">↓</span>
  <article style="width: 100%; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #e6f4ea; box-sizing: border-box;">
    <h2 style="margin: 0 0 4px 0; font-size: 16px; font-weight: 700; color: #0f172a;">Comercio.Api</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">SalesController · SaleService · SaleRepository</p>
  </article>
  <span style="color: #475569; font-size: 14px; line-height: 1; user-select: none;">↓</span>
  <article style="width: 100%; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #fbf2e3; box-sizing: border-box;">
    <h2 style="margin: 0 0 4px 0; font-size: 16px; font-weight: 700; color: #0f172a;">PostgreSQL 17</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">sales · sale_items · sale_payments · stock_movements</p>
  </article>
</section>

## 3. Orden de trabajo

Propongo dividir el desarrollo en estas etapas:

1. Interfaz POS: estructura HTML y estilos CSS.
2. Lectura de códigos: conectar el campo de lectura con GET /api/products/barcode/{code}.
3. Carrito: agregar productos, modificar cantidades y calcular importes.
4. Cobro: medios de pago, importe recibido y vuelto.
5. Backend de ventas: implementar SalesController, SaleService y SaleRepository.
6. Confirmación: registrar la venta, los pagos y los movimientos de stock mediante transacciones PostgreSQL.
7. Integración ARCA: autorización de comprobantes y obtención del CAE.

Hay una cuestión arquitectónica que cuidaremos especialmente: no debemos mantener una transacción PostgreSQL abierta mientras esperamos una respuesta de ARCA. Diseñaremos la confirmación para contemplar errores, reintentos y conciliación de operaciones.

## 4. Comencemos por el frontend existente

Antes de crear archivos nuevos, quiero respetar la estructura que ya utilizamos para Productos.

Compartime los archivos actuales que definen la página principal, el menú de navegación y los estilos CSS. Así incorporaremos la opción POS y construiremos la pantalla dentro de la aplicación existente, sin duplicar estructuras ni alterar el ABM de productos.

También revisaremos cómo se determina el precio de venta y si incluye IVA, porque eso condicionará los cálculos de la factura.

# POS

## 1. CSS

Los estilos generales ya contemplan tipografía, colores, contenedores, botones y diseño adaptable a pantallas pequeñas. Podemos reutilizarlos para POS. site.css

## 2. Estructura de archivos que propongo

Mantenemos los archivos actuales y agregamos solamente los necesarios:

~~~text
wwwroot/
│
├── index.html
│
├── pos.html
│
├── css/
│   ├── site.css
│   └── pos.css
│
└── js/
    ├── products.js
    └── pos.js
~~~

* index.html: administración de productos.
* pos.html: pantalla de punto de venta.
* site.css: estilos compartidos.
* pos.css: estilos particulares de POS.
* products.js: permanece dedicado al ABM.
* pos.js: lectura de códigos, carrito, cantidades y cálculos.

Agregaremos navegación para pasar de Productos a POS y viceversa.

## 3. Diseño funcional de POS

Propongo esta distribución:

<section style="width: 100%; max-width: 780px; border: 1px solid #e2e8f0; border-radius: 12px; padding: 20px; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #ffffff; color: #0f172a; box-sizing: border-box;">
  <header style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px;">
    <strong style="font-size: 16px; font-weight: 700;">Mercado María Luz</strong>
    <span style="background-color: #dcfce7; color: #15803d; font-size: 12px; font-weight: 600; padding: 4px 10px; border-radius: 6px;">Caja 1</span>
  </header>
  <h1 style="margin: 0 0 16px 0; font-size: 20px; font-weight: 700;">Punto de venta</h1>
  <div style="margin-bottom: 28px;">
    <label style="display: block; font-size: 14px; font-weight: 600; color: #334155; margin-bottom: 8px;">Código de barras</label>
    <div style="display: flex; align-items: center; gap: 10px; border: 1.5px solid #476c8a; border-radius: 8px; padding: 10px 14px; margin-bottom: 8px; background-color: #ffffff; box-sizing: border-box;">
      <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="#475569" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink: 0;">
        <path d="M3 7V5a2 2 0 0 1 2-2h2" />
        <path d="M17 3h2a2 2 0 0 1 2 2v2" />
        <path d="M21 17v2a2 2 0 0 1-2 2h-2" />
        <path d="M7 21H5a2 2 0 0 1-2-2v-2" />
        <line x1="8" y1="8" x2="8" y2="16" />
        <line x1="12" y1="8" x2="12" y2="16" />
        <line x1="16" y1="8" x2="16" y2="16" />
      </svg>
      <input type="text" placeholder="Escanear producto..." style="width: 100%; border: none; outline: none; font-size: 16px; color: #0f172a; background: transparent; font-family: inherit;">
    </div>
    <p style="margin: 0; font-size: 13px; color: #475569;">El campo conservará el foco después de cada lectura.</p>
  </div>
  <div style="margin-bottom: 18px;">
    <h2 style="margin: 0 0 14px 0; font-size: 16px; font-weight: 700;">Detalle de la venta</h2>
    <table style="width: 100%; border-collapse: collapse; font-size: 14px;">
      <thead>
        <tr style="border-bottom: 1px solid #e2e8f0; color: #334155;">
          <th style="text-align: left; padding: 0 0 12px 0; font-weight: 600;">Producto</th>
          <th style="text-align: right; padding: 0 0 12px 0; font-weight: 600; width: 90px;">Cant.</th>
          <th style="text-align: right; padding: 0 0 12px 0; font-weight: 600; width: 150px;">Importe</th>
        </tr>
      </thead>
      <tbody>
        <tr style="border-bottom: 1px solid #e2e8f0;">
          <td style="padding: 14px 0; color: #0f172a;">Aceite Mezcla Cocinero</td>
          <td style="padding: 14px 0; text-align: right; color: #0f172a;">1</td>
          <td style="padding: 14px 0; text-align: right; color: #0f172a;">$ 3.663,33</td>
        </tr>
      </tbody>
    </table>
  </div>
  <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 18px;">
    <strong style="font-size: 16px; font-weight: 700;">Total</strong>
    <strong style="font-size: 22px; font-weight: 700; color: #15803d;">$ 3.663,33</strong>
  </div>
  <div style="margin-bottom: 24px;">
    <span style="display: block; font-size: 14px; font-weight: 600; color: #334155; margin-bottom: 8px;">Medio de pago</span>
    <div style="padding: 8px 12px; font-size: 16px; color: #0f172a;">Efectivo</div>
  </div>
  <div style="display: flex; flex-direction: column; gap: 12px; margin-bottom: 24px; padding: 0 12px; font-size: 16px;">
    <div style="display: flex; justify-content: space-between; align-items: center;">
      <span style="color: #475569;">Importe recibido</span>
      <strong style="font-weight: 600; color: #0f172a;">$ 4.000,00</strong>
    </div>
    <div style="display: flex; justify-content: space-between; align-items: center;">
      <span style="color: #475569;">Vuelto</span>
      <strong style="font-weight: 600; color: #0f172a;">$ 336,67</strong>
    </div>
  </div>
  <button type="button" style="width: 100%; background-color: #f1f5f9; color: #0f172a; border: none; border-radius: 8px; padding: 14px; font-size: 16px; font-weight: 600; cursor: pointer; margin-bottom: 12px; font-family: inherit;">Confirmar venta</button>
  <p style="margin: 0; font-size: 13px; color: #475569;">Esquema ilustrativo de la distribución; todavía no es una pantalla funcional.</p>
</section>

## 4. Dos cuestiones que debemos resolver

Hay un detalle técnico que detecté en los archivos: `index.html` carga los recursos desde `/comercioLu2/`, mientras que `products.js` realiza las consultas a la API mediante `/comercioLu/api/`. No necesariamente está mal, pero mantendremos esa configuración coherente al incorporar POS.

Y hay una cuestión funcional importante para calcular correctamente los importes.

¿El campo salePrice de la tabla products representa el precio final al público, es decir, incluye el IVA?

Por ejemplo, si un producto tiene precio de venta de $ 3.663,33 y una tasa de IVA del 21 %, ¿ese importe es lo que paga el cliente o debemos sumarle el IVA?

Esta decisión afecta los cálculos de cada renglón, el total de la venta y los importes que posteriormente enviaremos a ARCA.

# sale_price con IVA o sin IVA

El diálogo de alta y modificación de productos, en su pié cuenta con "Tasa de IVA" y "Categoría de IVA", entonces, ¿implica que el campo `salePrice` de la tabla `products` representa el precio sin IVA? Es más coherente que `salePrice` sea sin IVA.

Considerando el diseño que venimos desarrollando, es más coherente que products.sale_price represente el precio de venta sin IVA.

La presencia de los campos «Tasa de IVA» y «Categoría de IVA» en el formulario de productos permite definir cómo se calcula el impuesto correspondiente a cada producto. Sin embargo, por sí sola no determina si el precio almacenado incluye o excluye el IVA. Esa decisión debe quedar establecida explícitamente en las reglas del sistema.

En nuestro caso, recomiendo adoptar el siguiente criterio:

## 1. Precio del producto

* purchase_price: precio de compra sin IVA, si decidimos mantener ese mismo criterio para las compras.
* sale_price: precio de venta unitario sin IVA.
* vat_rate: tasa de IVA aplicable.
* vat_category: categoría fiscal del producto.

## 2. Cálculo del importe de una venta

Por ejemplo, para un producto con:

| Concepto                | Importe   |
|-------------------------|-----------|
| Precio unitario sin IVA | $3.663,33 |
| Cantidad                | 1         |
| Tasa de IVA             | 21 %      |
| Neto gravado            | $3.663,33 |
| IVA                     | $769,30   |
| Total                   | $4.432,63 |

La fórmula sería:

<section style="display: inline-flex; flex-direction: column; gap: 28px; padding: 20px 24px; background-color: #f8f9fa; color: #0f172a; font-family: 'Cambria Math', 'Times New Roman', Georgia, serif; font-size: 22px; line-height: 1.2; box-sizing: border-box;">
  <p style="margin: 0; display: flex; align-items: center; gap: 7px;">
    <var style="font-style: italic;">IVA</var>
    <span>=</span>
    <var style="font-style: italic;">Neto</var>
    <span>&times;</span>
    <span style="display: inline-flex; flex-direction: column; align-items: center; text-align: center; vertical-align: middle; margin-left: 2px;">
      <var style="font-style: italic; padding: 0 4px 3px 4px; border-bottom: 1.5px solid #0f172a; width: 100%; box-sizing: border-box;">Tasa</var>
      <span style="padding: 3px 4px 0 4px;">100</span>
    </span>
  </p>
  <p style="margin: 0; display: flex; align-items: center; gap: 7px;">
    <var style="font-style: italic;">Total</var>
    <span>=</span>
    <var style="font-style: italic;">Neto</var>
    <span>+</span>
    <var style="font-style: italic;">IVA</var>
  </p>
</section>

Para productos exentos o no gravados, el IVA será cero.

## 3. Coherencia con las tablas existentes

Esta decisión también coincide con las restricciones que ya definimos para sale_items:

* net_amount = subtotal - discount_amount
* vat_amount = ROUND(net_amount * vat_rate / 100, 2)
* total = net_amount + vat_amount

Por lo tanto, no necesitamos cambiar el criterio de cálculo de esas columnas.

## 4. Una distinción importante

El precio almacenado en products.sale_price será el precio unitario sin IVA, pero el POS deberá mostrar al usuario el importe final que debe pagar el cliente, incluyendo el IVA.

Así evitamos confundir el precio utilizado para los cálculos fiscales con el precio final de venta.

Mi recomendación: establezcamos definitivamente que sale_price es un importe sin IVA y mantengamos ese criterio en toda la aplicación: productos, ventas, detalle de ventas y facturación ARCA.

# sale_price es un importe sin IVA

Queda establecido como regla definitiva del sistema: products.sale_price es el precio unitario de venta sin IVA. El POS calculará el IVA según vat_rate y vat_category, y mostrará el importe final que debe pagar el cliente.

Vamos a implementar el POS integrado con la arquitectura existente, sin modificar el funcionamiento del ABM de productos:

* Frontend: pos.html, css/pos.css y js/pos.js.
* Backend: SalesController, SaleService, ISaleService, SaleRepository, ISaleRepository y los modelos/DTO necesarios.
* Base de datos: utilizaremos las tablas sales, sale_items, sale_payments y stock_movements que ya existen.

La confirmación de una venta deberá guardar la cabecera, los artículos, los pagos, descontar el stock y registrar sus movimientos dentro de una única transacción PostgreSQL. La integración con ARCA y la obtención del CAE quedarán para una etapa posterior.

Estructura y criterios de implementación

Revisé los archivos del frontend y el esquema de PostgreSQL. Mantendremos site.css como hoja compartida y agregaremos estilos específicos en pos.css. La página de productos seguirá funcionando independientemente. index.html, site.css y products.js

El POS tendrá estas funciones:

1. Lectura de códigos de barras, con el foco preparado para el lector.
2. Incorporación de productos al carrito; si se escanea nuevamente uno ya agregado, aumenta su cantidad.
3. Modificación de cantidades y eliminación de artículos.
4. Cálculo de importes por artículo, subtotal, descuentos, IVA y total.
5. Pagos combinados: efectivo, débito, crédito, transferencia y otros.
6. Confirmación de la venta, con validación definitiva del stock en el servidor.

El backend obtendrá los precios y los datos fiscales desde PostgreSQL; no confiará en los importes enviados por JavaScript. También bloqueará los productos durante la validación del stock para evitar que dos operaciones simultáneas vendan las mismas unidades. Las tablas existentes contemplan los datos necesarios para registrar los artículos, los pagos y los movimientos de stock.

En las tablas sales, sale_payments y stock_movements, el campo user_id es obligatorio. Además, sales admite asociar la operación a una sesión de caja mediante cash_session_id.

Cuando se ingrese a la página POS se pedirá logín al cobrador, que se validará con un registro de la tabla public.users. Quedará logueado indefinidamente y cada cobro a un cliente se asingará a ese cobrador.

Entonces implementaremos un inicio de sesión del cobrador al ingresar al POS, utilizando los registros de public.users.

El funcionamiento será el siguiente:

1. Al abrir pos.html, si no existe una sesión iniciada, se mostrará el formulario de acceso.
2. El cobrador ingresará sus credenciales.
3. El backend validará las credenciales contra public.users y comprobará que el usuario esté habilitado.
4. Si son correctas, se iniciará la sesión y se mostrará el POS con el nombre del cobrador.
5. La sesión permanecerá activa indefinidamente, incluso al cerrar y volver a abrir el navegador, hasta que el cobrador cierre sesión explícitamente.
6. Cada venta y sus pagos quedarán asociados al user_id del cobrador autenticado. El backend obtendrá ese identificador de la sesión, nunca de un dato enviado por JavaScript.

Autenticación y persistencia

Podemos utilizar una sesión persistente mediante un token. El servidor validará ese token en cada operación protegida del POS. La contraseña se almacenará como hash, nunca en texto plano.

Una aclaración: que la sesión no expire es una simplificación deliberada para este proyecto. No sería una configuración recomendable para un sistema comercial en producción.

La estructura de public.users contiene todos los campos necesarios para implementar el acceso del cobrador sin modificar esa tabla.

Podemos utilizar:

| Columna       | Uso en el login                                          |
!---------------|----------------------------------------------------------|
| id            | Identificador del cobrador que se asignará a cada venta. |
| username      | Nombre de usuario ingresado en el formulario.            |
| password_hash | Hash contra el que se verificará la contraseña.          |
| full_name     | Nombre que se mostrará en el POS.                        |
| active        | Determina si el cobrador puede iniciar sesión.           |

La restricción users_username_key garantiza que no existan dos usuarios con el mismo nombre de acceso.

## 1. Persistencia del login

Como querés que el cobrador permanezca identificado indefinidamente, incluso después de cerrar el navegador, propongo utilizar una sesión persistente administrada por el servidor:

- Al ingresar correctamente, el servidor genera un token aleatorio.
- El navegador lo conserva en una cookie HttpOnly, Secure y SameSite.
- El servidor conserva el hash del token y el user_id asociado.
- Cada solicitud protegida del POS valida esa sesión.
- Al cerrar sesión, se invalida el token en la base de datos y se elimina la cookie.

Así no necesitamos guardar contraseñas ni tokens accesibles desde JavaScript. Tampoco necesitamos modificar public.users.

## 2. Tabla para las sesiones persistentes

Creación de tabla public.user_sessions para mantener el historial de sesiones y revocarlas sin alterar public.users.

~~~sql
CREATE TABLE public.user_sessions (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id bigint NOT NULL REFERENCES public.users(id) ON DELETE CASCADE,
    token_hash varchar(64) NOT NULL UNIQUE,
    created_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    last_seen_at timestamptz,
    revoked_at timestamptz
);
CREATE INDEX idx_user_sessions_user_id ON public.user_sessions(user_id);
~~~

No incorporamos una fecha de vencimiento: la sesión permanece activa hasta que el cobrador cierre sesión o se revoque desde el servidor.

Además, cada vez que se valida una sesión, comprobaremos que el usuario siga teniendo active = true. Por lo tanto, desactivar un cobrador impedirá que continúe utilizando el POS.

## 3. Flujo de autenticación

<section style="width: 100%; max-width: 780px; border: 1px solid #e2e8f0; border-radius: 12px; padding: 24px 20px; display: flex; flex-direction: column; align-items: center; gap: 14px; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f8fafc; box-sizing: border-box;">
  <article style="width: 100%; text-align: center; padding: 4px 12px; box-sizing: border-box;">
    <h2 style="margin: 0 0 6px 0; font-size: 16px; font-weight: 700; color: #0f172a;">pos.html</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">Comprueba si existe una sesión válida.</p>
  </article>
  <span style="color: #475569; font-size: 15px; line-height: 1; user-select: none;">↓</span>
  <div style="width: 100%; display: grid; grid-template-columns: repeat(auto-fit, minmax(240px, 1fr)); gap: 12px; box-sizing: border-box;">
    <article style="border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #ffffff; box-sizing: border-box;">
      <h3 style="margin: 0 0 4px 0; font-size: 15px; font-weight: 700; color: #0f172a;">Sin sesión</h3>
      <p style="margin: 0; font-size: 13px; color: #475569;">Formulario de login</p>
    </article>
    <article style="border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #ffffff; box-sizing: border-box;">
      <h3 style="margin: 0 0 4px 0; font-size: 15px; font-weight: 700; color: #0f172a;">Con sesión</h3>
      <p style="margin: 0; font-size: 13px; color: #475569;">Acceso al POS</p>
    </article>
  </div>
  <span style="color: #475569; font-size: 15px; line-height: 1; user-select: none;">↓</span>
  <article style="width: 100%; text-align: center; padding: 4px 12px; box-sizing: border-box;">
    <h2 style="margin: 0 0 6px 0; font-size: 16px; font-weight: 700; color: #0f172a;">AuthController / AuthService</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">Verifica las credenciales, crea o valida la sesión y obtiene el usuario autenticado.</p>
  </article>
  <span style="color: #475569; font-size: 15px; line-height: 1; user-select: none;">↓</span>
  <article style="width: 100%; border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px 20px; text-align: center; background-color: #ffffff; box-sizing: border-box;">
    <h2 style="margin: 0 0 4px 0; font-size: 16px; font-weight: 700; color: #0f172a;">PostgreSQL</h2>
    <p style="margin: 0; font-size: 14px; color: #475569;">users · user_sessions</p>
  </article>
</section>

En cada venta, el backend utilizará el user_id obtenido de la sesión autenticada para completar sales.user_id, sale_payments.user_id y stock_movements.user_id, según corresponda. Nunca aceptará ese identificador como dato confiable enviado por JavaScript.

## 4. PasswordHasher<TUser> de ASP.NET Core Identity

Los registros actuales de public.users tienen contraseñas almacenadas en password_hash generadas con PasswordHasher<TUser> de NET 10.0 con Core Identity (Microsoft.Extensions.Identity.Core).

El servicio de autenticación utilizará la misma implementación de PasswordHasher<TUser> que generó esos hashes, mediante VerifyHashedPassword.

## 5. Verificación de credenciales

El proceso será:

1. Buscar el usuario por username.
2. Comprobar que exista y que active = true.
3. Verificar la contraseña ingresada contra password_hash.
4. Si la verificación es correcta, crear una sesión persistente.
5. Devolver los datos públicos del cobrador (id, username y full_name), sin exponer nunca password_hash.

Un detalle importante: VerifyHashedPassword devuelve un resultado que puede ser Success, Failed o SuccessRehashNeeded. En este último caso, podremos actualizar el hash con el formato vigente.

## 6. Organización de los archivos

Estructura para el backend:

~~~text
Comercio.Api/
│
├── Controllers/
│   ├── ProductsController.cs
│   ├── AuthController.cs
│   └── SalesController.cs
│
├── Services/
│   ├── ProductService.cs
│   ├── AuthService.cs
│   └── SaleService.cs
│
├── Repositories/
│   ├── ProductRepository.cs
│   └── UserRepository.cs
│
├── Interfaces/
│   ├── IProductService.cs
│   ├── IAuthService.cs
│   └── IUserRepository.cs
│
├── Models/
│   ├── LoginRequest.cs
│   └── AuthenticatedUser.cs
│
└── Program.cs
~~~

La tabla user_sessions que propusimos anteriormente completará el mecanismo de persistencia.

## 7. Endpoints de autenticación

| Método | Endpoint         | Función                                                 |
|--------|------------------|---------------------------------------------------------|
| POST   | /api/auth/login  | Autentica al cobrador y crea la sesión.                 |
| GET    | /api/auth/me     | Comprueba la sesión y devuelve el cobrador autenticado. |
| POST   | /api/auth/logout | Revoca la sesión y elimina la cookie.                   |

El POS consultará /api/auth/me al cargarse. Si no existe una sesión válida, mostrará el formulario de acceso; si existe, mostrará directamente la pantalla de cobro.

## 8. Orden de implementación

Orden de implementación:

1. Crear user_sessions en PostgreSQL.
2. Implementar UserRepository e IUserRepository.
3. Implementar AuthService e IAuthService.
4. Implementar AuthController.
5. Configurar la autenticación y autorización en Program.cs.
6. Crear el formulario de login en pos.html y su comportamiento en pos.js.

# Implementar el POS

## Falta

1. Controllers/SalesController.cs
2. repositorio de ventas
3. Services/SaleService.cs
4. ISaleService.cs
5. ISaleRepository.cs
6. SaleRepository.cs
7. modelos de solicitud de una venta para recibir los artículos
8. modelos de respuesta de una venta para los pagos
9. pos.html
10. css/pos.css
11. js/pos.js

## 1. Archivos de autenticación

Estos son los archivos nuevos que podemos implementar sin alterar el ABM de productos:

* Interfaces/IAuthService.cs
* Interfaces/IUserRepository.cs
* Models/LoginRequest.cs
* Models/AuthenticatedUser.cs
* Repositories/UserRepository.cs
* Services/AuthService.cs
* Controllers/AuthController.cs

La autenticación reutilizará PasswordHasher<TUser> y los hashes que ya están almacenados en public.users. La sesión persistente se guardará en user_sessions, y el token se enviará mediante una cookie protegida.

Models/LoginRequest.cs

~~~cs
using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models;

public sealed class LoginRequest
{
    [Required]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Password { get; set; } = string.Empty;
}
~~~

Models/AuthenticatedUser.cs

Este modelo contiene exclusivamente los datos públicos del cobrador.

~~~cs
namespace Comercio.Api.Models;

public sealed class AuthenticatedUser
{
    public long Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;
}
~~~

Interfaces/IUserRepository.cs

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Interfaces;

public interface IUserRepository
{
    Task<UserCredentials?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default
    );

    Task UpdatePasswordHashAsync(
        long userId,
        string passwordHash,
        CancellationToken cancellationToken = default
    );

    Task CreateSessionAsync(
        long userId,
        string tokenHash,
        CancellationToken cancellationToken = default
    );

    Task<AuthenticatedUser?> GetSessionUserAsync(
        string tokenHash,
        CancellationToken cancellationToken = default
    );

    Task RevokeSessionAsync(
        string tokenHash,
        CancellationToken cancellationToken = default
    );
}

public sealed class UserCredentials
{
    public long Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public bool Active { get; set; }
}
~~~

Interfaces/IAuthService.cs

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Interfaces;

public interface IAuthService
{
    Task<(AuthenticatedUser User, string Token)?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default
    );

    Task<AuthenticatedUser?> GetSessionUserAsync(
        string token,
        CancellationToken cancellationToken = default
    );

    Task LogoutAsync(
        string token,
        CancellationToken cancellationToken = default
    );
}
~~~

Repositories/UserRepository.cs

Esta implementación utiliza el mismo mecanismo de conexión que el repositorio de productos: Database.OpenConnectionAsync().

~~~cs
using System.Security.Cryptography;
using System.Text;
using Comercio.Api.Data;
using Comercio.Api.Interfaces;
using Comercio.Api.Models;
using Npgsql;

namespace Comercio.Api.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly Database _database;

    public UserRepository(Database database)
    {
        _database = database;
    }

    public async Task<UserCredentials?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id,
                username,
                password_hash,
                full_name,
                active
            FROM users
            WHERE username = @username;
            """;

        await using var connection =
            await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("username", username);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new UserCredentials
        {
            Id = reader.GetInt64(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            FullName = reader.GetString(3),
            Active = reader.GetBoolean(4)
        };
    }

    public async Task UpdatePasswordHashAsync(
        long userId,
        string passwordHash,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE users
            SET password_hash = @password_hash
            WHERE id = @id;
            """;

        await using var connection =
            await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", userId);
        command.Parameters.AddWithValue("password_hash", passwordHash);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task CreateSessionAsync(
        long userId,
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO user_sessions (
                user_id,
                token_hash
            )
            VALUES (
                @user_id,
                @token_hash
            );
            """;

        await using var connection =
            await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("user_id", userId);
        command.Parameters.AddWithValue("token_hash", tokenHash);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<AuthenticatedUser?> GetSessionUserAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                u.id,
                u.username,
                u.full_name
            FROM user_sessions s
            INNER JOIN users u ON u.id = s.user_id
            WHERE s.token_hash = @token_hash
              AND s.revoked_at IS NULL
              AND u.active = TRUE;
            """;

        await using var connection =
            await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("token_hash", tokenHash);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        var user = new AuthenticatedUser
        {
            Id = reader.GetInt64(0),
            Username = reader.GetString(1),
            FullName = reader.GetString(2)
        };

        await reader.CloseAsync();

        const string updateSql = """
            UPDATE user_sessions
            SET last_seen_at = CURRENT_TIMESTAMP
            WHERE token_hash = @token_hash
              AND revoked_at IS NULL;
            """;

        await using var updateCommand =
            new NpgsqlCommand(updateSql, connection);

        updateCommand.Parameters.AddWithValue(
            "token_hash",
            tokenHash
        );

        await updateCommand.ExecuteNonQueryAsync(cancellationToken);

        return user;
    }

    public async Task RevokeSessionAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE user_sessions
            SET revoked_at = CURRENT_TIMESTAMP
            WHERE token_hash = @token_hash
              AND revoked_at IS NULL;
            """;

        await using var connection =
            await _database.OpenConnectionAsync(cancellationToken);

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("token_hash", tokenHash);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
~~~

Services/AuthService.cs

~~~cs
using System.Security.Cryptography;
using System.Text;
using Comercio.Api.Interfaces;
using Comercio.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace Comercio.Api.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _repository;

    private readonly PasswordHasher<AuthenticatedUser> _hasher;

    public AuthService(IUserRepository repository)
    {
        _repository = repository;
        _hasher = new PasswordHasher<AuthenticatedUser>();
    }

    public async Task<(AuthenticatedUser User, string Token)?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        string username = request.Username.Trim();

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return null;
        }

        var credentials = await _repository.GetByUsernameAsync(
            username,
            cancellationToken
        );

        if (credentials is null || !credentials.Active)
            return null;

        var user = new AuthenticatedUser
        {
            Id = credentials.Id,
            Username = credentials.Username,
            FullName = credentials.FullName
        };

        var verification = _hasher.VerifyHashedPassword(
            user,
            credentials.PasswordHash,
            request.Password
        );

        if (verification == PasswordVerificationResult.Failed)
            return null;

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            string newHash = _hasher.HashPassword(
                user,
                request.Password
            );

            await _repository.UpdatePasswordHashAsync(
                user.Id,
                newHash,
                cancellationToken
            );
        }

        byte[] randomBytes = RandomNumberGenerator.GetBytes(32);

        string token = Convert.ToBase64String(randomBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');

        string tokenHash = HashToken(token);

        await _repository.CreateSessionAsync(
            user.Id,
            tokenHash,
            cancellationToken
        );

        return (user, token);
    }

    public Task<AuthenticatedUser?> GetSessionUserAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Task.FromResult<AuthenticatedUser?>(null);

        return _repository.GetSessionUserAsync(
            HashToken(token),
            cancellationToken
        );
    }

    public Task LogoutAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Task.CompletedTask;

        return _repository.RevokeSessionAsync(
            HashToken(token),
            cancellationToken
        );
    }

    private static string HashToken(string token)
    {
        byte[] hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(token)
        );

        return Convert.ToHexString(hash);
    }
}
~~~

Controllers/AuthController.cs

El controlador establece la cookie y la utiliza para consultar la sesión. No devuelve el token en el JSON.

~~~cs
using Comercio.Api.Interfaces;
using Comercio.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private const string CookieName = "comercio_session";

    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.LoginAsync(
            request,
            cancellationToken
        );

        if (result is null)
        {
            return Unauthorized(new
            {
                message = "Usuario o contraseña incorrectos."
            });
        }

        Response.Cookies.Append(
            CookieName,
            result.Value.Token,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                IsEssential = true
            }
        );

        return Ok(result.Value.User);
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me(
        CancellationToken cancellationToken)
    {
        if (!Request.Cookies.TryGetValue(
            CookieName,
            out string? token))
        {
            return Unauthorized();
        }

        var user = await _service.GetSessionUserAsync(
            token,
            cancellationToken
        );

        if (user is null)
        {
            Response.Cookies.Delete(CookieName);

            return Unauthorized();
        }

        return Ok(user);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        CancellationToken cancellationToken)
    {
        if (Request.Cookies.TryGetValue(
            CookieName,
            out string? token))
        {
            await _service.LogoutAsync(
                token,
                cancellationToken
            );
        }

        Response.Cookies.Delete(
            CookieName,
            new CookieOptions
            {
                Path = "/",
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                HttpOnly = true
            }
        );

        return NoContent();
    }
}
~~~

## 2. Registro de dependencias

En Program.cs habrá que registrar los servicios y repositorios:

~~~cs
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
~~~

Agregado del paquete Microsoft.Extensions.Identity.Core:

~~~bash
cd /home/llopez/Projects/aplicWebdotnet10/backend/Comercio.Api
dotnet add package Microsoft.Extensions.Identity.Core
~~~

Importante: estos endpoints administran la sesión, pero todavía no constituyen por sí solos una protección automática de todos los endpoints. Antes de habilitar el POS debemos incorporar la validación de sesión a las operaciones protegidas, especialmente a las ventas. No alcanza con ocultar la pantalla en JavaScript.

## 3. Sobre los archivos de ventas

Para completar los otros archivos de tu lista:

* Controllers/SalesController.cs
* Services/SaleService.cs

necesitamos agregar también ISaleService, ISaleRepository, SaleRepository y los modelos de solicitud y respuesta de una venta.

Hay dos decisiones que prefiero no inventar porque afectan directamente la lógica de caja:

1. Caja abierta: ¿querés exigir que exista una sesión de caja abierta en cash_sessions para poder confirmar una venta?
2. Cliente: ¿el POS debe comenzar con un cliente predeterminado «Consumidor final» o debe permitir seleccionar un cliente registrado?

Con esas dos definiciones podemos completar la implementación de ventas respetando las tablas existentes, los importes sin IVA de products.sale_price y la transacción PostgreSQL que debe registrar la venta, los pagos y los movimientos de stock de forma atómica.

# Caja abierta

¿Qué significa exigir que exista una sesión de caja abierta en cash_sessions para poder confirmar una venta?

Significa que, antes de permitir que el POS registre una venta, el sistema debe comprobar que la caja registradora esté abierta y habilitada para operar.

En tu aplicación, la tabla public.cash_sessions representa los períodos durante los cuales la caja permanece abierta.

## 1. ¿Cómo funciona una sesión de caja?

Imaginemos que el comercio comienza su jornada.

Apertura de caja

El cobrador inicia sesión y abre la caja indicando, por ejemplo, un importe inicial de $50.000.

El sistema registra en cash_sessions:

| Campo            | Valor de ejemplo         |
|------------------|--------------------------|
| cash_register_id | 1                        |
| opened_by        | 3                        |
| opened_at        | Fecha y hora de apertura |
| opening_amount   | $50.000                  |
| status           | OPEN                     |

Durante la jornada

El cobrador puede realizar ventas. Cada venta queda asociada a esa sesión mediante sales.cash_session_id.

Los pagos también pueden asociarse a la misma sesión mediante sale_payments.cash_session_id.

Cierre de caja

Al finalizar la jornada, el cobrador realiza el cierre. El sistema registra:

* Quién cerró la caja (closed_by).
* Cuándo se cerró (closed_at).
* El importe contado (closing_amount).
* El estado CLOSED.

<section style="width: 100%; max-width: 780px; border: 1px solid #e2e8f0; border-radius: 12px; padding: 20px 24px; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f8fafc; color: #0f172a; box-sizing: border-box;">
  <h2 style="margin: 0 0 18px 0; font-size: 16px; font-weight: 700; color: #0f172a;">Ciclo de una sesión de caja</h2>
  <ol style="list-style: none; margin: 0; padding: 0; display: flex; flex-direction: column; gap: 6px;">
    <li style="display: flex; gap: 14px;">
      <div style="display: flex; flex-direction: column; align-items: center; width: 16px; flex-shrink: 0;">
        <span style="font-size: 15px; line-height: 1.4; color: #334155;">1</span>
        <span style="width: 1px; flex-grow: 1; background-color: #cbd5e1; margin-top: 6px;"></span>
      </div>
      <div style="padding-bottom: 12px;">
        <h3 style="margin: 0 0 12px 0; font-size: 15px; font-weight: 700; line-height: 1.4; color: #0f172a;">Apertura</h3>
        <span style="display: inline-block; background-color: #dcfce7; color: #15803d; font-size: 11px; font-weight: 700; letter-spacing: 0.4px; padding: 3px 8px; border-radius: 6px; margin-bottom: 12px;">OPEN</span>
        <p style="margin: 0; font-size: 14px; color: #1e293b;">Se registra el importe inicial.</p>
      </div>
    </li>
    <li style="display: flex; gap: 14px;">
      <div style="display: flex; flex-direction: column; align-items: center; width: 16px; flex-shrink: 0;">
        <span style="font-size: 15px; line-height: 1.4; color: #334155;">2</span>
        <span style="width: 1px; flex-grow: 1; background-color: #cbd5e1; margin-top: 6px;"></span>
      </div>
      <div style="padding-bottom: 12px;">
        <h3 style="margin: 0 0 6px 0; font-size: 15px; font-weight: 700; line-height: 1.4; color: #0f172a;">Operaciones</h3>
        <p style="margin: 0; font-size: 14px; color: #1e293b;">Ventas y pagos asociados a la sesión abierta.</p>
      </div>
    </li>
    <li style="display: flex; gap: 14px;">
      <div style="display: flex; flex-direction: column; align-items: center; width: 16px; flex-shrink: 0;">
        <span style="font-size: 15px; line-height: 1.4; color: #334155;">3</span>
      </div>
      <div>
        <h3 style="margin: 0 0 12px 0; font-size: 15px; font-weight: 700; line-height: 1.4; color: #0f172a;">Cierre</h3>
        <span style="display: inline-block; background-color: #e2e8f0; color: #334155; font-size: 11px; font-weight: 700; letter-spacing: 0.4px; padding: 3px 8px; border-radius: 6px; margin-bottom: 12px;">CLOSED</span>
        <p style="margin: 0; font-size: 14px; color: #1e293b;">Se registra el importe contado y el responsable del cierre.</p>
      </div>
    </li>
  </ol>
</section>

## 2. ¿Qué significa exigir la caja abierta para vender?

Si establecemos esa regla, el comportamiento del POS sería:

Si existe una sesión abierta, permite confirmar ventas.

Si no existe una sesión abierta, permite ingresar al POS, pero no confirmar ventas.

Si la caja se cierra, ya no permite registrar nuevas ventas en esa sesión.

Además, cada venta queda vinculada a la sesión correspondiente. Esto permite posteriormente consultar cuánto se vendió durante cada jornada y comparar los importes registrados con el dinero contado al cierre.

## 3. ¿Qué sucede si no exigimos una caja abierta?

Podríamos permitir ventas sin una sesión de caja, aprovechando que sales.cash_session_id y sale_payments.cash_session_id admiten valores NULL.

En ese caso, las ventas quedarían registradas, pero no estarían vinculadas a una apertura y cierre de caja.

## 4. Mi recomendación

Para tu aplicación de aprendizaje, que administra un único comercio y una sola caja, recomiendo exigir una sesión de caja abierta para confirmar cada venta.

De esa manera implementamos un circuito comercial coherente:

1. El cobrador inicia sesión.
2. Abre la caja e indica el importe inicial.
3. Realiza las ventas.
4. Cierra la caja al finalizar.
5. Consulta los resultados de la jornada.

Esto también permite controlar que cada operación esté asociada al cobrador y a la sesión de caja correspondientes.

La autenticación del cobrador y la apertura de caja son dos operaciones diferentes: iniciar sesión no significa abrir automáticamente la caja.

# Regla del sistema

El sistema exige una sesión de caja abierta para confirmar cada venta.

sales.cash_session_id y sale_payments.cash_session_id no admiten valores NULL.

* sales.cash_session_id: NOT NULL. Toda venta debe estar asociada a una sesión de caja abierta.
* sale_payments.cash_session_id: NOT NULL. Todo pago debe estar asociado a una sesión de caja.

Por lo tanto, al confirmar una venta, el backend deberá verificar que la sesión de caja exista y esté en estado OPEN. Si no existe una sesión abierta, rechazará la operación.

~~~sql
ALTER TABLE public.sales ALTER COLUMN cash_session_id SET NOT NULL;
ALTER TABLE public.sale_payments ALTER COLUMN cash_session_id SET NOT NULL;
~~~

Antes de ejecutar estas instrucciones, conviene comprobar que no existan registros con valores NULL:

~~~sql
SELECT id FROM public.sales WHERE cash_session_id IS NULL;
SELECT id FROM public.sale_payments WHERE cash_session_id IS NULL;
~~~

Si existen registros, habrá que corregirlos antes de aplicar las restricciones.

Una validación adicional importante: el cash_session_id de cada pago debe coincidir con el cash_session_id de su venta. Así evitamos que una venta quede asociada a una caja y sus pagos a otra.

Mantendremos esta última condición como una regla de integridad de la base de datos, además de validarla en el backend.

~~~text
1. Organización de los archivos
La estructura propuesta es:
backend/
└── Comercio.Api/
    ├── Controllers/
    │   └── SalesController.cs
    │
    ├── Interfaces/
    │   ├── ISaleService.cs
    │   └── ISaleRepository.cs
    │
    ├── Models/
    │   ├── Requests/
    │   │   ├── SaleCreateRequest.cs
    │   │   └── SaleItemRequest.cs
    │   │
    │   └── Responses/
    │       ├── SaleResponse.cs
    │       ├── SalePaymentResponse.cs
    │       └── SaleItemResponse.cs
    │
    ├── Repositories/
    │   └── SaleRepository.cs
    │
    └── Services/
        └── SaleService.cs

frontend/
├── pos.html
├── css/
│   └── pos.css
└── js/
    └── pos.js
~~~

Los modelos de solicitud y respuesta estarán separados para no mezclar los datos que envía el navegador con los datos que devuelve el servidor.

## Responsabilidad de cada archivo

| Archivo | Responsabilidad |
|---------|-----------------|
SalesController.cs	Recibir las solicitudes HTTP y devolver las respuestas.
ISaleRepository.cs	Definir las operaciones de persistencia de ventas.
SaleRepository.cs	Ejecutar SQL mediante Npgsql y administrar la transacción PostgreSQL.
ISaleService.cs	Definir las operaciones de negocio de ventas.
SaleService.cs	Validar artículos, precios, IVA, pagos, caja y stock.
SaleCreateRequest.cs	Recibir los datos generales de la venta y sus artículos.
SaleItemRequest.cs	Recibir el identificador y la cantidad de cada artículo.
SaleResponse.cs	Devolver los datos de la venta confirmada.
SalePaymentResponse.cs	Devolver los medios e importes de los pagos.
SaleItemResponse.cs	Devolver los artículos, importes y datos fiscales.
pos.html	Estructura del punto de venta.
pos.css	Presentación y distribución visual.
pos.js	Escaneo de códigos, carrito, cantidades, pagos y comunicación con la API.

## Reglas que respetará la implementación

Quedan incorporadas las decisiones que ya establecimos:

1. El cobrador debe iniciar sesión y su identidad se obtiene de la sesión autenticada, nunca de un userId enviado por JavaScript.
2. Es obligatorio que exista una sesión de caja abierta para confirmar una venta.
3. sales.cash_session_id y sale_payments.cash_session_id serán NOT NULL.
4. El identificador de caja de los pagos debe coincidir con el de la venta.
5. El precio de products.sale_price es sin IVA.
6. El backend obtiene los precios y las tasas fiscales directamente de PostgreSQL. No confía en los importes calculados por JavaScript.
7. Al escanear repetidamente un producto se incrementa su cantidad en el carrito.
8. El stock se descuenta exclusivamente al confirmar la venta.
9. La cabecera, los artículos, los pagos, los movimientos de stock y la actualización del inventario se guardan dentro de una única transacción PostgreSQL.
10. Si falla una operación, se revierte toda la transacción.
11. Se admiten pagos combinados: efectivo, débito, crédito, transferencia y otros.
12. La integración con ARCA y la obtención del CAE se mantienen como una etapa posterior.

## Una decisión pendiente antes de escribir el código

Necesito definir cómo identificaremos al cliente de cada venta.

¿Querés que el POS utilice siempre Consumidor final automáticamente, sin pedir datos del cliente, o que permita seleccionar un cliente de public.customers, manteniendo Consumidor final como opción predeterminada?

Esta decisión afecta los modelos de solicitud, el servicio, el repositorio y la interfaz del POS. Una vez definida, puedo desarrollar los once archivos completos y coherentes entre sí. 

# Consumidor final o cliente

Debería existir en POS un cuadro combinado cuyo valor por defecto sea "Consumidor final", si el cobrador no lo varía, queda como "Consumidor final", en la lista de ese cuadro combinado, deberían estar los registros del resultado del query "SELECT name FROM public.customers ORDER BY name;", para que el cobrador elija uno si lo necesita, En el caso que la tabla public.customers, no tenga registros, la venta se hará a "Consumidor final".\

El POS tendrá un cuadro combinado (select) cuyo valor inicial será Consumidor final.

Su comportamiento será el siguiente:

1. Al cargar el POS, el frontend solicitará los clientes al backend.
2. El backend ejecutará la consulta:

SELECT id, name
FROM public.customers
ORDER BY name;

3. El primer elemento del cuadro combinado será Consumidor final, que no necesita estar registrado en public.customers.
4. A continuación aparecerán los clientes obtenidos de PostgreSQL, ordenados alfabéticamente.
5. Si el cobrador no modifica la selección, la venta se registrará como Consumidor final.
6. Si selecciona otro cliente, se utilizará su identificador (customer_id) para registrar la venta.
7. Si public.customers no contiene registros, el selector tendrá únicamente Consumidor final y la venta podrá realizarse normalmente.

Ejemplo visual

Cliente

Consumidor finalLos clientes que aparecen debajo de Consumidor final son ilustrativos; se cargarán desde PostgreSQL.
Efectos en la implementación
Esto incorpora una operación adicional al backend:

GET /api/customers

Su responsabilidad será devolver los clientes ordenados por nombre. No necesitamos incluir datos innecesarios: el POS solamente requiere id y name.

En SaleCreateRequest.cs, el cliente podrá representarse mediante:

~~~cs
public long? CustomerId { get; set; }
~~~

* null: Consumidor final.
* Un identificador válido: cliente seleccionado.

El backend comprobará que el cliente exista antes de registrar la venta. La selección predeterminada no dependerá de que exista un registro especial de Consumidor final en la tabla.

Con esta decisión queda definido el comportamiento del selector de clientes. Podemos incorporarlo a los once archivos del POS y agregar el endpoint de consulta de clientes al backend.

# Ajustes en AuthController

A. Persistencia de la cookie

Actualmente no establecés MaxAge ni Expires. Por lo tanto, la cookie es de sesión del navegador y no garantiza que el usuario continúe autenticado después de cerrar el navegador.

En el método Login, agregá:

~~~cs
MaxAge = TimeSpan.FromDays(3650),
~~~

Por ejemplo:

~~~cs
new CookieOptions
{
    HttpOnly = true,
    Secure = true,
    SameSite = SameSiteMode.Strict,
    Path = "/",
    IsEssential = true,
    MaxAge = TimeSpan.FromDays(3650)
}
~~~

La sesión de la base de datos seguirá sin vencimiento automático; el usuario continuará autenticado hasta cerrar sesión o revocar su sesión. La duración de diez años corresponde a la persistencia de la cookie en el navegador.

B. Propiedad Secure

En tu instalación, Apache recibe las conexiones HTTPS y se comunica con Kestrel mediante HTTP en localhost:5080. Por eso, Request.IsHttps podría ser false, aunque el usuario acceda mediante HTTPS.

Como tu aplicación se publica exclusivamente mediante HTTPS, conviene establecer Secure = true en producción. Así, el navegador solamente enviará la cookie mediante conexiones seguras.

## Cómo utilizaremos esta autenticación para la caja

El controlador de caja leerá la misma cookie:

~~~cs
private const string CookieName = "comercio_session";
~~~

Y obtendrá el usuario autenticado mediante:

~~~cs
var user = await _authService.GetSessionUserAsync(
    token,
    cancellationToken
);
~~~

No recibirá userId desde el navegador. De esa manera, nadie podrá indicar arbitrariamente quién abrió o cerró una sesión de caja.

## Próximo paso: gestión de sesiones de caja

Propongo implementar estos archivos:

| Archivo                                    | Responsabilidad                  |
|--------------------------------------------|----------------------------------|
| Interfaces/ICashSessionRepository.cs       | Contrato de acceso a PostgreSQL  |
| Interfaces/ICashSessionService.cs          | Contrato de la lógica de caja    |
| Models/Requests/OpenCashSessionRequest.cs  | Importe inicial                  |
| Models/Requests/CloseCashSessionRequest.cs | Importe final                    |
| Repositories/CashSessionRepository.cs      | Operaciones SQL                  |
| Services/CashSessionService.cs             | Validaciones y reglas de negocio |
| Controllers/CashSessionsController.cs      | API de caja                      |

Los endpoints serán:

* GET /api/cash-sessions/current: consultar la sesión abierta.
* POST /api/cash-sessions/open: abrir la caja indicando el importe inicial.
* POST /api/cash-sessions/close: cerrar la caja indicando el importe final.

La apertura y el cierre se ejecutarán dentro de transacciones PostgreSQL. Además, respetaremos las restricciones SQL que ya aplicaste y el índice único que impide tener dos sesiones abiertas para la misma caja.

Una decisión de funcionamiento: cualquier cajero autenticado podrá consultar y cerrar la sesión abierta de la caja principal; closed_by registrará quién realizó efectivamente el cierre. Esto permite que un cajero diferente al que abrió la caja pueda hacerse cargo del cierre.

Con esta estructura podemos continuar sin modificar tus cuatro archivos de autenticación, salvo los dos ajustes de la cookie indicados arriba.

# Implementar

La autenticación se reutilizará mediante IAuthService; el cajero se identificará exclusivamente con la cookie comercio_session. La caja será la única caja activa configurada en cash_register, sin aceptar cashRegisterId, userId ni cashSessionId enviados por el navegador.

Los tres endpoints tendrán estas reglas:

* Consultar: devuelve la sesión abierta o indica que no hay ninguna.
* Abrir: exige un importe inicial no negativo y que no exista otra sesión abierta.
* Cerrar: exige un importe final no negativo y que exista una sesión abierta.

## 1. Modelo de respuesta adicional

Además de los siete archivos solicitados, necesitamos representar la sesión de caja que devuelve la API. Creá Models/CashSession.cs:

~~~cs
namespace Comercio.Api.Models;

public sealed class CashSession
{
    public long Id { get; set; }

    public long CashRegisterId { get; set; }

    public string CashRegisterName { get; set; } = string.Empty;

    public long OpenedBy { get; set; }

    public string OpenedByName { get; set; } = string.Empty;

    public long? ClosedBy { get; set; }

    public string? ClosedByName { get; set; }

    public DateTime OpenedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public decimal OpeningAmount { get; set; }

    public decimal? ClosingAmount { get; set; }

    public string Status { get; set; } = string.Empty;
}
~~~

La respuesta incluirá quién abrió la caja, quién la cerró, los importes y las fechas correspondientes.

## 2. Interfaces

Interfaces/ICashSessionRepository.cs

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Interfaces;

public interface ICashSessionRepository
{
    Task<CashSession?> GetCurrentAsync(
        CancellationToken cancellationToken = default
    );

    Task<CashSession> OpenAsync(
        long userId,
        decimal openingAmount,
        CancellationToken cancellationToken = default
    );

    Task<CashSession> CloseAsync(
        long userId,
        decimal closingAmount,
        CancellationToken cancellationToken = default
    );
}
~~~

Interfaces/ICashSessionService.cs

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Interfaces;

public interface ICashSessionService
{
    Task<CashSession?> GetCurrentAsync(
        CancellationToken cancellationToken = default
    );

    Task<CashSession> OpenAsync(
        long userId,
        decimal openingAmount,
        CancellationToken cancellationToken = default
    );

    Task<CashSession> CloseAsync(
        long userId,
        decimal closingAmount,
        CancellationToken cancellationToken = default
    );
}
~~~

La diferencia es que el repositorio trabaja con PostgreSQL y el servicio aplica las reglas de negocio.

## 3. Modelos de las solicitudes

Models/Requests/OpenCashSessionRequest.cs

~~~cs
using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class OpenCashSessionRequest
{
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal OpeningAmount { get; set; }
}
~~~

Models/Requests/CloseCashSessionRequest.cs

~~~cs
using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class CloseCashSessionRequest
{
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal ClosingAmount { get; set; }
}
~~~

Ambos importes se validan en el servidor. Además, PostgreSQL conserva sus propias restricciones CHECK como segunda protección.

## 4. Repositorio PostgreSQL

Repositories/CashSessionRepository.cs

Esta implementación utiliza Database y Npgsql, igual que ProductRepository.

Hay tres decisiones importantes:

1. La apertura bloquea la fila de la caja activa mediante FOR UPDATE, evitando aperturas simultáneas.
2. El índice único parcial uq_cash_sessions_open sigue siendo la última defensa contra dos sesiones abiertas.
3. El cierre bloquea la sesión abierta antes de actualizarla.

~~~cs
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
~~~

Una observación sobre la concurrencia: la consulta FOR UPDATE bloquea las filas de las cajas activas. Como tu instalación tiene una sola caja activa, esto permite serializar las aperturas y cierres. Si en el futuro se habilitan varias cajas, el bloqueo seguirá limitándose a las filas activas, aunque cada operación deberá identificar la caja correspondiente.

## 5. Servicio de caja

Services/CashSessionService.cs

El servicio valida los importes antes de llamar al repositorio. También impide que un identificador de usuario inválido llegue a las operaciones de caja.

~~~cs
using Comercio.Api.Interfaces;
using Comercio.Api.Models;

namespace Comercio.Api.Services;

public sealed class CashSessionService : ICashSessionService
{
    private readonly ICashSessionRepository _repository;

    public CashSessionService(ICashSessionRepository repository)
    {
        _repository = repository;
    }

    public Task<CashSession?> GetCurrentAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetCurrentAsync(cancellationToken);
    }

    public Task<CashSession> OpenAsync(
        long userId,
        decimal openingAmount,
        CancellationToken cancellationToken = default)
    {
        ValidateUser(userId);
        ValidateAmount(openingAmount);

        return _repository.OpenAsync(
            userId,
            openingAmount,
            cancellationToken
        );
    }

    public Task<CashSession> CloseAsync(
        long userId,
        decimal closingAmount,
        CancellationToken cancellationToken = default)
    {
        ValidateUser(userId);
        ValidateAmount(closingAmount);

        return _repository.CloseAsync(
            userId,
            closingAmount,
            cancellationToken
        );
    }

    private static void ValidateUser(long userId)
    {
        if (userId <= 0)
        {
            throw new ArgumentException(
                "El usuario autenticado no es válido."
            );
        }
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException(
                "El importe no puede ser negativo."
            );
        }

        if (amount > 999999999999.99m)
        {
            throw new ArgumentException(
                "El importe supera el máximo permitido."
            );
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new ArgumentException(
                "El importe no puede tener más de dos decimales."
            );
        }
    }
}
~~~

El límite de importe coincide con la capacidad de numeric(14,2) de tus columnas opening_amount y closing_amount.

## 6. Controlador HTTP

Controllers/CashSessionsController.cs

Este controlador reutiliza IAuthService y la cookie comercio_session.

* Si no existe una cookie válida, responde 401 Unauthorized.
* Si ya hay una sesión abierta al intentar abrir, responde 409 Conflict.
* Si no hay una sesión abierta al intentar cerrar, responde 409 Conflict.
* Si se intenta operar con una configuración incorrecta de cajas activas, responde 409 Conflict.

~~~cs
using Comercio.Api.Interfaces;
using Comercio.Api.Models.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Comercio.Api.Controllers;

[ApiController]
[Route("api/cash-sessions")]
public sealed class CashSessionsController : ControllerBase
{
    private const string CookieName = "comercio_session";

    private readonly IAuthService _authService;
    private readonly ICashSessionService _service;

    public CashSessionsController(
        IAuthService authService,
        ICashSessionService service)
    {
        _authService = authService;
        _service = service;
    }

    // --------------------------------------------------------
    // Obtener la sesión actual
    // --------------------------------------------------------

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent(
        CancellationToken cancellationToken)
    {
        var user = await GetAuthenticatedUserAsync(
            cancellationToken
        );

        if (user is null)
            return Unauthorized();

        try
        {
            var session = await _service.GetCurrentAsync(
                cancellationToken
            );

            return Ok(new
            {
                authenticatedUser = user,
                session
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // --------------------------------------------------------
    // Abrir una sesión
    // --------------------------------------------------------

    [HttpPost("open")]
    public async Task<IActionResult> Open(
        OpenCashSessionRequest request,
        CancellationToken cancellationToken)
    {
        var user = await GetAuthenticatedUserAsync(
            cancellationToken
        );

        if (user is null)
            return Unauthorized();

        try
        {
            var session = await _service.OpenAsync(
                user.Id,
                request.OpeningAmount,
                cancellationToken
            );

            return Created(
                "/api/cash-sessions/current",
                session
            );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // --------------------------------------------------------
    // Cerrar la sesión actual
    // --------------------------------------------------------

    [HttpPost("close")]
    public async Task<IActionResult> Close(
        CloseCashSessionRequest request,
        CancellationToken cancellationToken)
    {
        var user = await GetAuthenticatedUserAsync(
            cancellationToken
        );

        if (user is null)
            return Unauthorized();

        try
        {
            var session = await _service.CloseAsync(
                user.Id,
                request.ClosingAmount,
                cancellationToken
            );

            return Ok(session);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // --------------------------------------------------------
    // Obtener el usuario autenticado desde la cookie
    // --------------------------------------------------------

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
            Response.Cookies.Delete(
                CookieName,
                new CookieOptions
                {
                    Path = "/",
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Strict,
                    HttpOnly = true
                }
            );
        }

        return user;
    }
}
~~~

## 7. Ajuste en el controlador

En CashSessionsController.cs, agregá este using:

~~~cs
using Comercio.Api.Models;
~~~

Y cambiá el tipo de retorno del método auxiliar:

~~~cs
private async Task<AuthenticatedUser?> GetAuthenticatedUserAsync(
    CancellationToken cancellationToken)
~~~

Así evitamos una referencia incorrecta al espacio de nombres Models.

## 8. Registrar los servicios en Program.cs

Agregá estas dos líneas junto a los registros existentes:

~~~cs
builder.Services.AddScoped<ICashSessionRepository, CashSessionRepository>();
builder.Services.AddScoped<ICashSessionService, CashSessionService>();
~~~

Los using ya existentes Comercio.Api.Repositories, Comercio.Api.Services y Comercio.Api.Interfaces permiten reconocer las clases e interfaces.

## 9. Compilar

Desde el directorio del proyecto:

~~~bash
cd /home/llopez/Projects/aplicWebdotnet10/backend/Comercio.Api
dotnet build
~~~

Antes de probar la apertura, verificá que la caja principal siga activa y que no haya sesiones abiertas:

~~~sql
SELECT
    id,
    name,
    active
FROM public.cash_register;

SELECT
    id,
    cash_register_id,
    opened_by,
    opened_at,
    opening_amount,
    status
FROM public.cash_sessions
ORDER BY id DESC;
~~~

## 10. Probar los endpoints

Una vez compilado el backend, las solicitudes serán las siguientes.

Consultar la sesión actual

~~~http
GET /api/cash-sessions/current
~~~

~~~bash
/usr/bin/curl -X GET -k -s https://www.luislopez.com.ar/comercioLu/api/cash-sessions/current | /usr/bin/jp '@'
~~~

Cuando la caja está cerrada responde:

~~~json
{
  "status": 401,
  "title": "Unauthorized",
  "traceId": "00-c19487dc0fa775faf77b54048aeea5ad-d19790a6bd868e7f-02",
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.2"
}
~~~

Si no hay una sesión abierta, la respuesta tendrá session: null.

Abrir la caja

~~~http
POST /api/cash-sessions/open
Content-Type: application/json
{
    "openingAmount": 50000.00
}
~~~

~~~bash
/usr/bin/curl -X POST -k -H "Content-Type: application/json" -d '{"openingAmount":50000.00}' https://www.luislopez.com.ar/comercioLu/api/cash-sessions/open | /usr/bin/jp '@'
~~~

Responde:

~~~json
{
  "status": 401,
  "title": "Unauthorized",
  "traceId": "00-ff4f049492affcff6ee8ad104bbbcb2c-a67809f3b93a117f-02",
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.2"
}
~~~

Cerrar la caja

~~~http
POST /api/cash-sessions/close
Content-Type: application/json
{
    "closingAmount": 78500.00
}
~~~

~~~bash
/usr/bin/curl -X POST -k -H "Content-Type: application/json" -d '{"closingAmount":78500.00}' https://www.luislopez.com.ar/comercioLu/api/cash-sessions/close | /usr/bin/jp '@'
~~~

Responde:

~~~json
~~~


La cookie de autenticación debe acompañar las tres solicitudes. En JavaScript, si utilizás fetch desde un origen distinto al de la API, configurá credentials: "include" y asegurate de que CORS permita credenciales y el origen concreto de tu frontend.

Importante: estos archivos implementan la apertura, consulta y cierre de caja, pero todavía no implementan el cálculo de efectivo esperado a partir de las ventas y movimientos. El closingAmount es el importe contado e informado por el cajero al cerrar.

Cuando ejecutes dotnet build, compartime cualquier error de compilación que aparezca. Después podemos probar la autenticación, abrir una sesión y verificar que PostgreSQL registre correctamente opened_by, closed_by y los importes.
