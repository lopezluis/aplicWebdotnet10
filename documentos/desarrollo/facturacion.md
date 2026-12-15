# Modulo facturación

Hasta ahora las tablas existentes son:

```
 Esquema |       Nombre       | Tipo  | Dueño  
---------+--------------------+-------+--------
 public  | products           | tabla | llopez
 public  | customers          | tabla | llopez
 public  | sales              | tabla | llopez
 public  | sale_items         | tabla | llopez
 public  | sale_payments      | tabla | llopez
 public  | cash_sessions      | tabla | llopez
 public  | stock_movements    | tabla | llopez
 public  | users              | tabla | llopez
 public  | arca_configuration | tabla | llopez
 public  | cash_register      | tabla | llopez
 public  | categories         | tabla | llopez
 public  | price_history      | tabla | llopez
 public  | purchase_items     | tabla | llopez
 public  | purchases          | tabla | llopez
 public  | suppliers          | tabla | llopez
(15 filas)
```
De las cuales solo 1 se utiliza: "products".

El esquema para facturación:

| Tabla existente | Responsabilidad                          |
|-----------------|------------------------------------------|
| products        | Productos a la venta al público          |
| customers       | Clientes del comercio                    |
| sales           | Encabezado de la factura                 |
| sale_items      | Detalle de los productos facturados      |
| sale_payments   | Medios de pago                           |
| cash_sessions   | Registros del pago del cliente           |
| stock_movements | Movimientos de existencias               |
| users           | Usuario del sistem que emitió la factura |

El diseño debe contemplar también las particularidades de la facturación electrónica argentina: tipos de comprobantes, punto de venta, numeración, CAE y su vencimiento. Mantendremos la integración con ARCA mediante WSFEv1 y comenzaremos en homologación.

## 1. Relaciones entre las tablas

La estructura conceptual será la siguiente:

<div style="border: 1px solid #ccc; border-radius: 8px; padding: 16px; margin: 12px 0;">
    <div style="display: flex; flex-direction: column; align-items: center; gap: 8px;">
        <div style="width: 100%; max-width: 420px; border: 1px solid #ccc; border-radius: 6px; padding: 12px; text-align: center; background-color: #f0f0f0;">
            <strong>customers</strong>
        </div>
        <div style="font-size: 18px; color: #666;">↓</div>
        <div style="width: 100%; max-width: 420px; border: 1px solid #999; border-radius: 6px; padding: 14px; text-align: center; background-color: #e8e8e8;">
            <strong>sales</strong>
            <div style="font-size: 13px; color: #555; margin-top: 5px;">Encabezado de la factura</div>
        </div>
        <div style="display: flex; justify-content: center; gap: 24px; width: 100%; flex-wrap: wrap;">
            <div style="display: flex; flex-direction: column; align-items: center; flex: 1; min-width: 130px;">
                <div style="font-size: 18px; color: #666;">↓</div>
                <div style="width: 100%; border: 1px solid #ccc; border-radius: 6px; padding: 12px; text-align: center;">
                    <strong>sale_items</strong>
                    <div style="font-size: 12px; color: #666; margin-top: 5px;">Detalle de productos</div>
                </div>
                <div style="font-size: 18px; color: #666;">↑</div>
                <div style="width: 100%; border: 1px solid #ccc; border-radius: 6px; padding: 12px; text-align: center;">
                    <strong>products</strong>
                </div>
            </div>
            <div style="display: flex; flex-direction: column; align-items: center; flex: 1; min-width: 130px;">
                <div style="font-size: 18px; color: #666;">↓</div>
                <div style="width: 100%; border: 1px solid #ccc; border-radius: 6px; padding: 12px; text-align: center;">
                    <strong>sale_payments</strong>
                    <div style="font-size: 12px; color: #666; margin-top: 5px;">Medios de pago</div>
                </div>
                <div style="font-size: 18px; color: #666;">↑</div>
                <div style="width: 100%; border: 1px solid #ccc; border-radius: 6px; padding: 12px; text-align: center;">
                    <strong>cash_sessions</strong>
                </div>
            </div>
        </div>
        <div style="font-size: 18px; color: #666;">↓</div>
        <div style="width: 100%; max-width: 420px; border: 1px solid #ccc; border-radius: 6px; padding: 12px; text-align: center;">
            <strong>stock_movements</strong>
            <div style="font-size: 13px; color: #666; margin-top: 5px;">
                Movimientos de existencias asociados a productos y facturas
            </div>
        </div>
        <div style="font-size: 12px; color: #666; text-align: center; margin-top: 8px;">
            'users' registra quién emite las facturas y quién realiza los movimientos de stock.
        </div>
    </div>
</div>

Las relaciones tienen estas características:

* Una factura puede contener varios productos.
* Cada ítem conserva una copia de la descripción y el precio del producto al momento de facturarlo.
* Una factura puede recibir uno o varios pagos.
* Cada movimiento de stock corresponde a un producto y registra su origen.
* Las operaciones de facturación y actualización del stock deben realizarse dentro de una misma transacción PostgreSQL.

## 2. Diseño de sales

La tabla sales representa tanto la operación comercial como el comprobante fiscal asociado.

Tiene los siguientes campos:

| Campo           | Tipo PostgreSQL                                                       | Descripción                 |
|-----------------|-----------------------------------------------------------------------|-----------------------------|
| id              | bigint NOT NULL                                                       | Identificador               |
| customer_id     | bigint                                                                | Cliente, opcional           |
| user_id         | bigint NOT NULL                                                       | Usuario que emite           |
| cash_session_id | bigint                                                                | Sesión de caja              |
| sale_date       | timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL           | Fecha de emisión            |
| subtotal        | numeric(14,2) DEFAULT 0 NOT NULL                                      | Importe neto                |
| discount        | numeric(14,2) DEFAULT 0 NOT NULL                                      | Descuentos                  |
| tax_amount      | numeric(14,2) DEFAULT 0 NOT NULL                                      | IVA                         |
| total           | numeric(14,2) DEFAULT 0 NOT NULL                                      | Importe total               |
| status          | character varying(20) DEFAULT 'CONFIRMED'::character varying NOT NULL | Estado comercial            |
| invoice_type    | smallint                                                              | Código de comprobante ARCA  |
| point_of_sale   | smallint                                                              | Punto de venta              |
| invoice_number  | integer                                                               | Número de comprobante       |
| cae             | character varying(14)                                                 | Código de autorización      |
| cae_expiration  | date                                                                  | Vencimiento del CAE         |
| arca_status     | character varying(20)                                                 | Estado de autorización ARCA |
| arca_response   | jsonb                                                                 | Respuesta de ARCA           |

También guardaremos una copia de los datos fiscales del cliente: nombre o razón social, tipo y número de documento, condición frente al IVA y domicilio. Esto es importante porque los datos del cliente pueden cambiar después de emitir una factura.

## 3. Diseño de sale_items

Esta tabla conserva los datos de cada producto facturado, independientemente de las modificaciones posteriores en products.

| Campo      | Tipo PostgreSQL                  | Descripción                 |
|------------|----------------------------------|-----------------------------|
| id         | bigint NOT NULL                  | Identificador               |
| sale_id    | bigint NOT NULL                  | Factura a la que pertenece  |
| product_id | bigint NOT NULL                  | Producto original           |
| quantity   | numeric(14,3) NOT NULL           | Cantidad                    |
| unit_price | numeric(14,4) NOT NULL           | Precio unitario             |
| discount   | numeric(14,2) DEFAULT 0 NOT NULL | Descuento de la línea       |
| subtotal   | numeric(14,2) NOT NULL           | Importe antes del descuento |

### Campos posiblemente faltantes

| Campo           | Tipo PostgreSQL | Descripción                 |
|-----------------|-----------------|-----------------------------|
| product_code    | VARCHAR(40)     | Código histórico            |
| description     | VARCHAR(150)    | Descripción histórica       |
| unit            | VARCHAR(20)     | Unidad de medida            |
| unit_price      | NUMERIC(14,4)   | Precio unitario             |
| net_amount      | NUMERIC(14,2)   | Importe neto                |
| vat_rate        | NUMERIC(5,2)    | Alícuota de IVA             |
| vat_amount      | NUMERIC(14,2)   | Importe de IVA              |
| total           | NUMERIC(14,2)   | Total de la línea           |

La relación con products debe impedir que se elimine físicamente un producto que tenga facturas asociadas. En la aplicación se utiliza la baja lógica, mediante active = FALSE, por lo que esta restricción es coherente con el diseño.

## 4. Diseño de sale_payments

Una factura puede tener varios pagos. Por ejemplo, un cliente puede pagar una parte en efectivo y otra con tarjeta de débito.

| Campo          | Tipo PostgreSQL                                             | Descripción             |
|----------------|-------------------------------------------------------------|-------------------------|
| id             | bigint NOT NULL                                             | Identificador           |
| sale_id        | bigint NOT NULL                                             | Factura correspondiente |
| payment_method | character varying(20) NOT NULL                              | Medio de pago           |
| amount         | numeric(14,2) NOT NULL                                      | Importe recibido        |
| payment_date   | timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL | Fecha del pago          |

### Campos posiblemente faltantes

| Campo           | Tipo PostgreSQL | Descripción             |
|-----------------|-----------------|-------------------------|
| cash_session_id | BIGINT          | Sesión de caja          |
| reference       | VARCHAR(100)    | Referencia de operación |

Los medios de pago iniciales serán:

* CASH
* DEBIT_CARD
* CREDIT_CARD
* TRANSFER
* OTHER

La suma de los pagos debe coincidir con el importe que se pretende cobrar, pero no necesariamente con el total de la factura si permitimos ventas a cuenta o pagos parciales. Esto último debe quedar definido en las reglas comerciales.

## 5. Tabla stock_movements

Su función será registrar todos los cambios de existencias.

| Campo          | Tipo PostgreSQL                                             | Descripción                         |
|----------------|-------------------------------------------------------------|-------------------------------------|
| id             | bigint NOT NULL                                             | Identificador                       |
| product_id     | bigint NOT NULL                                             | Producto afectado                   |
| user_id        | bigint NOT NULL                                             | Usuario responsable                 |
| movement_date  | timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL | Fecha del movimiento                |
| movement_type  | character varying(20) NOT NULL                              | Tipo de movimiento                  |
| quantity       | numeric(14,3) NOT NULL                                      | Cantidad positiva                   |
| reference_type | character varying(20)                                       |
| purchase_id    | bigint                                                      | Compra relacionada, si corresponde  |
| description    | character varying(250)                                      | Observaciones                       |

### Campos posiblemente faltantes

| Campo     | Tipo PostgreSQL | Descripción                         |
|-----------|-----------------|-------------------------------------|
| sale_id   | BIGINT          | Factura relacionada, si corresponde |
| direction | VARCHAR(3)      | Entrada o salida                    |

Tipos de movimiento:

| Tipo         | Dirección habitual | Significado                           |
|--------------|--------------------|---------------------------------------|
| PURCHASE     | IN                 | Ingreso por compra                    |
| SALE         | OUT                | Salida por venta                      |
| ADJUSTMENT   | IN / OUT           | Ajuste de inventario                  |
| RETURN       | IN                 | Devolución de cliente                 |
| CANCELLATION | IN                 | Reversión de una salida por anulación |

La cantidad siempre será positiva. La dirección determinará si aumenta o disminuye el stock.

Por ejemplo:

* Venta de 2 unidades: SALE, OUT, 2.
* Devolución de 1 unidad: RETURN, IN, 1.
* Ajuste negativo de 3 unidades: ADJUSTMENT, OUT, 3.

La tabla tendrá referencias explícitas a facturas y compras. Así evitamos una referencia polimórfica sin integridad referencial.

## 6. SQL para el esquema de facturación

El siguiente DDL representa el diseño objetivo. Es para PostgreSQL 17.12 y presupone que las tablas de soporte products, customers, users, cash_sessions y purchases tienen identificadores BIGINT.

No lo ejecutes todavía sobre tu base actual: sales, sale_items, sale_payments y stock_movements ya existen. Primero tenemos que revisar sus definiciones y preparar una migración segura, sin duplicar tablas ni perder información.

### 6.1. Tabla sales

~~~sql
CREATE TABLE public.sales (
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id BIGINT REFERENCES customers(id) ON DELETE RESTRICT,
    user_id BIGINT NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    cash_session_id BIGINT REFERENCES cash_sessions(id) ON DELETE RESTRICT,
    customer_name VARCHAR(150) NOT NULL,
    customer_document_type SMALLINT,
    customer_document_number VARCHAR(20),
    customer_tax_condition VARCHAR(50),
    customer_address VARCHAR(200),
    sale_type SMALLINT NOT NULL,
    point_of_sale INTEGER NOT NULL,
    sale_number BIGINT,
    issue_date TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    status VARCHAR(20) NOT NULL DEFAULT 'DRAFT',
    arca_status VARCHAR(20) NOT NULL DEFAULT 'PENDING',
    cae VARCHAR(14),
    cae_expiration DATE,
    arca_response JSONB,
    related_sale_id BIGINT REFERENCES sales(id) ON DELETE RESTRICT,
    subtotal NUMERIC(14,2) NOT NULL DEFAULT 0,
    discount_total NUMERIC(14,2) NOT NULL DEFAULT 0,
    vat_total NUMERIC(14,2) NOT NULL DEFAULT 0,
    other_taxes NUMERIC(14,2) NOT NULL DEFAULT 0,
    total NUMERIC(14,2) NOT NULL DEFAULT 0,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT chk_sales_type CHECK (sale_type BETWEEN 1 AND 99),
    CONSTRAINT chk_sales_point_of_sale CHECK (point_of_sale BETWEEN 1 AND 99998),
    CONSTRAINT chk_sales_number CHECK (sale_number IS NULL OR sale_number > 0),
    CONSTRAINT chk_sales_status CHECK (status IN ('DRAFT', 'ISSUED', 'CANCELLED')),
    CONSTRAINT chk_sales_arca_status CHECK (arca_status IN ('PENDING', 'APPROVED', 'REJECTED', 'NOT_REQUIRED')),
    CONSTRAINT chk_sales_cae CHECK (arca_status <> 'APPROVED' OR (cae IS NOT NULL AND cae_expiration IS NOT NULL AND sale_number IS NOT NULL)),
    CONSTRAINT chk_sales_amounts CHECK (subtotal >= 0 AND discount_total >= 0 AND discount_total <= subtotal AND vat_total >= 0 AND other_taxes >= 0 AND total >= 0 AND total = subtotal - discount_total + vat_total + other_taxes)
);
-- Evita duplicar un número de comprobante ARCA.
CREATE UNIQUE INDEX uq_sales_arca_number ON sales (point_of_sale, sale_type, sale_number) WHERE sale_number IS NOT NULL;
CREATE INDEX idx_sales_customer ON sales (customer_id);
CREATE INDEX idx_sales_issue_date ON sales (issue_date DESC);
CREATE INDEX idx_sales_status ON sales (status);
~~~

La restricción de unicidad impide que se registre dos veces el mismo número para un punto de venta y tipo de comprobante. El índice es parcial porque los borradores todavía pueden no tener numeración fiscal.

### 6.2. Tabla public.sale_items

~~~sql
CREATE TABLE public.sale_items (
    id bigint NOT NULL,
    sale_id bigint NOT NULL,
    product_id bigint NOT NULL,
    quantity numeric(14,3) NOT NULL,
    unit_price numeric(14,4) NOT NULL,
    discount_amount numeric(14,2) DEFAULT 0 NOT NULL,
    subtotal numeric(14,2) NOT NULL,
    product_code character varying(40) NOT NULL,
    description character varying(300) NOT NULL,
    unit character varying(20) NOT NULL,
    net_amount numeric(14,2) NOT NULL,
    vat_rate numeric(5,2) NOT NULL,
    vat_category character varying(15) NOT NULL,
    vat_amount numeric(14,2) NOT NULL,
    total numeric(14,2) NOT NULL,
    gross_subtotal numeric(14,2) NOT NULL,
    CONSTRAINT chk_sale_items_amounts CHECK (((net_amount = (subtotal - discount_amount)) AND (vat_amount = round(((net_amount * vat_rate) / (100)::numeric), 2)) AND (total = (net_amount + vat_amount)))),
    CONSTRAINT chk_sale_items_discount CHECK (((discount_amount >= (0)::numeric) AND (discount_amount <= subtotal))),
    CONSTRAINT chk_sale_items_price CHECK ((unit_price >= (0)::numeric)),
    CONSTRAINT chk_sale_items_quantity CHECK ((quantity > (0)::numeric)),
    CONSTRAINT chk_sale_items_vat_category CHECK (((vat_category)::text = ANY ((ARRAY['TAXED'::character varying, 'EXEMPT'::character varying, 'NOT_TAXED'::character varying])::text[]))),
    CONSTRAINT chk_sale_items_vat_exemption CHECK ((((vat_category)::text = 'TAXED'::text) OR (vat_rate = (0)::numeric))),
    CONSTRAINT chk_sale_items_vat_rate CHECK ((vat_rate = ANY (ARRAY[(0)::numeric, 2.5, (5)::numeric, 10.5, (21)::numeric, (27)::numeric])))
);
ALTER TABLE public.sale_items ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (SEQUENCE NAME public.sale_items_id_seq START WITH 1 INCREMENT BY 1 NO MINVALUE NO MAXVALUE CACHE 1);
ALTER TABLE ONLY public.sale_items ADD CONSTRAINT sale_items_pkey PRIMARY KEY (id);
CREATE INDEX idx_sale_items_product ON public.sale_items USING btree (product_id);
CREATE INDEX idx_sale_items_sale ON public.sale_items USING btree (sale_id);
ALTER TABLE ONLY public.sale_items ADD CONSTRAINT sale_items_product_id_fkey FOREIGN KEY (product_id) REFERENCES public.products(id);
ALTER TABLE ONLY public.sale_items ADD CONSTRAINT sale_items_sale_id_fkey FOREIGN KEY (sale_id) REFERENCES public.sales(id) ON DELETE RESTRICT;
~~~

### 6.3. Tabla public.sale_payments

La acondiciono de la siguiente forma:

~~~sql
ALTER TABLE public.sale_payments ADD COLUMN cash_session_id BIGINT, ADD COLUMN reference VARCHAR(100);
ALTER TABLE public.sale_payments ADD CONSTRAINT sale_payments_cash_session_id_fkey FOREIGN KEY (cash_session_id) REFERENCES public.cash_sessions(id) ON DELETE RESTRICT;
ALTER TABLE public.sale_payments ADD COLUMN user_id BIGINT NOT NULL;
ALTER TABLE public.sale_payments ADD CONSTRAINT sale_payments_user_id_fkey FOREIGN KEY (user_id) REFERENCES public.users(id) ON DELETE RESTRICT;
~~~

Quedando así:

~~~sql
CREATE TABLE public.sale_payments (
    id bigint NOT NULL,
    sale_id bigint NOT NULL,
    payment_method character varying(20) NOT NULL,
    amount numeric(14,2) NOT NULL,
    payment_date timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    cash_session_id bigint,
    reference character varying(100),
    user_id bigint NOT NULL,
    CONSTRAINT chk_sale_payments_amount CHECK ((amount > (0)::numeric)),
    CONSTRAINT chk_sale_payments_method CHECK (((payment_method)::text = ANY ((ARRAY['CASH'::character varying, 'DEBIT_CARD'::character varying, 'CREDIT_CARD'::character varying, 'TRANSFER'::character varying, 'OTHER'::character varying])::text[])))
);
ALTER TABLE public.sale_payments ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (SEQUENCE NAME public.sale_payments_id_seq START WITH 1 INCREMENT BY 1 NO MINVALUE NO MAXVALUE CACHE 1);
ALTER TABLE ONLY public.sale_payments ADD CONSTRAINT sale_payments_pkey PRIMARY KEY (id);
CREATE INDEX idx_sale_payments_sale ON public.sale_payments USING btree (sale_id);
ALTER TABLE ONLY public.sale_payments ADD CONSTRAINT sale_payments_cash_session_id_fkey FOREIGN KEY (cash_session_id) REFERENCES public.cash_sessions(id) ON DELETE RESTRICT;
ALTER TABLE ONLY public.sale_payments ADD CONSTRAINT sale_payments_sale_id_fkey FOREIGN KEY (sale_id) REFERENCES public.sales(id) ON DELETE RESTRICT;
ALTER TABLE ONLY public.sale_payments ADD CONSTRAINT sale_payments_user_id_fkey FOREIGN KEY (user_id) REFERENCES public.users(id) ON DELETE RESTRICT;
~~~

### 6.4. Tabla public.stock_movements

Esta es la definición:

~~~sql
BEGIN;
-- 1. Agregar las columnas necesarias.
ALTER TABLE public.stock_movements ADD COLUMN sale_id BIGINT, ADD COLUMN direction VARCHAR(3);
-- 2. Eliminar reference_type.
ALTER TABLE public.stock_movements DROP COLUMN reference_type;
-- 3. Eliminar las restricciones CHECK anteriores.
ALTER TABLE public.stock_movements DROP CONSTRAINT chk_stock_movement_quantity, DROP CONSTRAINT chk_stock_movement_type;
-- 4. Actualizar las claves foráneas existentes.
ALTER TABLE public.stock_movements DROP CONSTRAINT stock_movements_product_id_fkey, DROP CONSTRAINT stock_movements_user_id_fkey;
ALTER TABLE public.stock_movements ADD CONSTRAINT stock_movements_product_id_fkey FOREIGN KEY (product_id) REFERENCES public.products(id) ON DELETE RESTRICT, ADD CONSTRAINT stock_movements_user_id_fkey FOREIGN KEY (user_id) REFERENCES public.users(id) ON DELETE RESTRICT;
-- 5. Crear las claves foráneas para ventas y compras.
ALTER TABLE public.stock_movements ADD CONSTRAINT stock_movements_sale_id_fkey FOREIGN KEY (sale_id) REFERENCES public.sales(id) ON DELETE RESTRICT, ADD CONSTRAINT stock_movements_purchase_id_fkey FOREIGN KEY (purchase_id) REFERENCES public.purchases(id) ON DELETE RESTRICT;
-- 6. Crear las nuevas restricciones CHECK.
ALTER TABLE public.stock_movements ADD CONSTRAINT chk_stock_movement_quantity CHECK (quantity > 0), ADD CONSTRAINT chk_stock_movement_type CHECK (movement_type IN ('PURCHASE', 'SALE', 'ADJUSTMENT', 'RETURN', 'CANCELLATION')), ADD CONSTRAINT chk_stock_movement_direction CHECK (direction IN ('IN', 'OUT')), ADD CONSTRAINT chk_stock_movement_origin CHECK ((movement_type = 'PURCHASE' AND purchase_id IS NOT NULL AND sale_id IS NULL AND direction = 'IN') OR (movement_type = 'SALE' AND sale_id IS NOT NULL AND purchase_id IS NULL AND direction = 'OUT') OR (movement_type = 'ADJUSTMENT' AND sale_id IS NULL AND purchase_id IS NULL ) OR (movement_type = 'RETURN' AND ((sale_id IS NOT NULL AND purchase_id IS NULL AND direction = 'IN') OR (purchase_id IS NOT NULL AND sale_id IS NULL AND direction = 'OUT'))) OR (movement_type = 'CANCELLATION' AND ((sale_id IS NOT NULL AND purchase_id IS NULL AND direction = 'IN') OR (purchase_id IS NOT NULL AND sale_id IS NULL AND direction = 'OUT'))));
-- 7. Crear los índices.
CREATE INDEX idx_stock_movements_sale ON public.stock_movements (sale_id) WHERE sale_id IS NOT NULL;
CREATE INDEX idx_stock_movements_purchase ON public.stock_movements (purchase_id) WHERE purchase_id IS NOT NULL;
COMMIT;
~~~

~~~sql
CREATE TABLE public.stock_movements (
    id bigint NOT NULL,
    product_id bigint NOT NULL,
    user_id bigint NOT NULL,
    movement_date timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    movement_type character varying(20) NOT NULL,
    quantity numeric(14,3) NOT NULL,
    purchase_id bigint,
    description character varying(250),
    sale_id bigint,
    direction character varying(3),
    CONSTRAINT chk_stock_movement_direction CHECK (((direction)::text = ANY ((ARRAY['IN'::character varying, 'OUT'::character varying])::text[]))),
    CONSTRAINT chk_stock_movement_origin CHECK (((((movement_type)::text = 'PURCHASE'::text) AND (purchase_id IS NOT NULL) AND (sale_id IS NULL) AND ((direction)::text = 'IN'::text)) OR (((movement_type)::text = 'SALE'::text) AND (sale_id IS NOT NULL) AND (purchase_id IS NULL) AND ((direction)::text = 'OUT'::text)) OR (((movement_type)::text = 'ADJUSTMENT'::text) AND (sale_id IS NULL) AND (purchase_id IS NULL)) OR (((movement_type)::text = 'RETURN'::text) AND (((sale_id IS NOT NULL) AND (purchase_id IS NULL) AND ((direction)::text = 'IN'::text)) OR ((purchase_id IS NOT NULL) AND (sale_id IS NULL) AND ((direction)::text = 'OUT'::text)))) OR (((movement_type)::text = 'CANCELLATION'::text) AND (((sale_id IS NOT NULL) AND (purchase_id IS NULL) AND ((direction)::text = 'IN'::text)) OR ((purchase_id IS NOT NULL) AND (sale_id IS NULL) AND ((direction)::text = 'OUT'::text)))))),
    CONSTRAINT chk_stock_movement_quantity CHECK ((quantity > (0)::numeric)),
    CONSTRAINT chk_stock_movement_type CHECK (((movement_type)::text = ANY ((ARRAY['PURCHASE'::character varying, 'SALE'::character varying, 'ADJUSTMENT'::character varying, 'RETURN'::character varying, 'CANCELLATION'::character varying])::text[])))
);
ALTER TABLE public.stock_movements ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (SEQUENCE NAME public.stock_movements_id_seq START WITH 1 INCREMENT BY 1 NO MINVALUE NO MAXVALUE CACHE 1);
ALTER TABLE ONLY public.stock_movements ADD CONSTRAINT stock_movements_pkey PRIMARY KEY (id);
CREATE INDEX idx_stock_movements_product ON public.stock_movements USING btree (product_id, movement_date);
CREATE INDEX idx_stock_movements_purchase ON public.stock_movements USING btree (purchase_id) WHERE (purchase_id IS NOT NULL);
CREATE INDEX idx_stock_movements_sale ON public.stock_movements USING btree (sale_id) WHERE (sale_id IS NOT NULL);
ALTER TABLE ONLY public.stock_movements ADD CONSTRAINT stock_movements_product_id_fkey FOREIGN KEY (product_id) REFERENCES public.products(id) ON DELETE RESTRICT;
ALTER TABLE ONLY public.stock_movements ADD CONSTRAINT stock_movements_purchase_id_fkey FOREIGN KEY (purchase_id) REFERENCES public.purchases(id) ON DELETE RESTRICT;
ALTER TABLE ONLY public.stock_movements ADD CONSTRAINT stock_movements_sale_id_fkey FOREIGN KEY (sale_id) REFERENCES public.sales(id) ON DELETE RESTRICT;
ALTER TABLE ONLY public.stock_movements ADD CONSTRAINT stock_movements_user_id_fkey FOREIGN KEY (user_id) REFERENCES public.users(id) ON DELETE RESTRICT;
~~~

La columna stock_delta es calculada por PostgreSQL: los ingresos producen valores positivos y las salidas valores negativos. Esto facilita consultar el historial y auditar las existencias.

## 7. Criterios de integridad que debemos mantener

Hay algunas reglas que no conviene delegar exclusivamente en la interfaz.

1. Transacciones: insertar la factura, sus ítems, sus pagos y los movimientos de stock debe realizarse dentro de una transacción cuando corresponda.
2. Stock: actualizar products.stock y registrar el movimiento correspondiente en la misma transacción.
3. Concurrencia: una venta no puede descontar existencias que ya fueron consumidas por otra operación. El descuento debe realizarse mediante una actualización condicional en PostgreSQL.
4. Facturas emitidas: no se eliminan físicamente ni se modifican sus datos fiscales. Una anulación se gestiona mediante el procedimiento fiscal correspondiente, normalmente una nota de crédito.
5. Numeración ARCA: debe respetarse la numeración correlativa y evitarse la asignación concurrente del mismo número.
6. Importes: los cálculos se realizan con decimal en C# y NUMERIC en PostgreSQL, no con float o double.
7. Historial: los datos de productos y clientes utilizados en una factura se conservan como fotografías históricas.

Importante: las restricciones SQL anteriores no sustituyen las reglas de negocio. Por ejemplo, la suma de los ítems debe coincidir con los totales de la factura, y la suma de pagos debe respetar el estado de cobro. Esas comprobaciones se realizarán en InvoiceService, dentro de la transacción correspondiente.

## 8. Cómo se actualizará el stock al facturar

El procedimiento en InvoiceService deberá ejecutar operaciones equivalentes a estas dentro de una transacción:

~~~sql
BEGIN;
-- Descontar las existencias solamente si hay stock suficiente.
UPDATE products SET stock = stock - @quantity WHERE id = @productId AND active = TRUE AND stock >= @quantity;
-- La aplicación debe comprobar que se modificó exactamente una fila.
-- Registrar el movimiento.
INSERT INTO stock_movements (product_id, user_id, invoice_id, movement_type, direction, quantity) VALUES (@productId, @userId, @invoiceId, 'SALE', 'OUT', @quantity);
COMMIT;
~~~

El ejemplo representa una línea de factura. En la implementación real, repetiremos la operación para todos los ítems y confirmaremos la transacción solamente cuando todos se hayan procesado correctamente. Si alguno falla, se ejecutará ROLLBACK.

## 9. Antes de ejecutar el SQL: revisar las tablas existentes

Este paso es fundamental para no perder las definiciones que ya tenés en PostgreSQL.

Conectate a la base de datos:

~~~bash
/usr/lib/postgresql/17/bin/psql --host=192.168.0.100 --port=5432 --username=llopez --password --dbname=comercioLu
~~~

Y ejecutá:

~~~sql
\d+ sales
\d+ sale_items
\d+ sale_payments
\d+ stock_movements
~~~

También conviene obtener las restricciones y los índices existentes:

~~~sql
SELECT tc.table_name, tc.constraint_name, tc.constraint_type FROM information_schema.table_constraints tc WHERE tc.table_schema = 'public' AND tc.table_name IN ('sales', 'sale_items', 'sale_payments', 'stock_movements') ORDER BY tc.table_name, tc.constraint_type;
~~~

Con esa información podremos determinar si corresponde renombrar las tablas existentes y adaptar sus columnas, o realizar una migración más específica.

## 10. Dos decisiones que debemos cerrar

Antes de implementar InvoiceService, hay dos cuestiones funcionales importantes:

### A. Tratamiento de los precios e IVA

¿Los valores de products.sale_price representan precios finales con IVA incluido o precios netos a los que posteriormente se agrega el IVA?

Esto determina cómo calcularemos los importes de invoice_items y cómo informaremos las bases imponibles a ARCA.

### B. Cobro de facturas

¿Querés que inicialmente todas las facturas se cobren por el importe total al momento de emitirlas, o necesitás admitir también pagos parciales y ventas a cuenta?

Mi propuesta es dejar preparada la estructura para múltiples pagos, aunque inicialmente la interfaz pueda exigir que el total quede cancelado.
Siguiente paso: compartime la salida de los cuatro comandos \d+ y definamos las dos cuestiones anteriores. Con eso podremos preparar un único script de migración SQL, compatible con tu base actual, sin duplicar tablas ni alterar innecesariamente los datos existentes.

La estructura propuesta conserva las decisiones anteriores del proyecto sobre una sola caja, sesiones de caja, productos con existencias decimales y facturación electrónica ARCA.

# Acondicionamiento de `public.sale_items`

Agregado de campos: "product_code, description, unit, discount_amount, net_amount, vat_rate, vat_category, vat_amount y total".

~~~sql
BEGIN;
-- Datos históricos del producto.
ALTER TABLE public.sale_items
    ADD COLUMN product_code VARCHAR(40),
    ADD COLUMN description VARCHAR(300),
    ADD COLUMN unit VARCHAR(20);
-- Importes y datos fiscales.
ALTER TABLE public.sale_items
    ADD COLUMN net_amount NUMERIC(14,2),
    ADD COLUMN vat_rate NUMERIC(5,2),
    ADD COLUMN vat_category VARCHAR(15),
    ADD COLUMN vat_amount NUMERIC(14,2),
    ADD COLUMN total NUMERIC(14,2);
-- Hacer obligatorios los nuevos campos.
ALTER TABLE public.sale_items
    ALTER COLUMN product_code SET NOT NULL,
    ALTER COLUMN description SET NOT NULL,
    ALTER COLUMN unit SET NOT NULL,
    ALTER COLUMN net_amount SET NOT NULL,
    ALTER COLUMN vat_rate SET NOT NULL,
    ALTER COLUMN vat_category SET NOT NULL,
    ALTER COLUMN vat_amount SET NOT NULL,
    ALTER COLUMN total SET NOT NULL;
ALTER TABLE public.sale_items
    RENAME COLUMN discount TO discount_amount;
-- Validar categoría fiscal.
ALTER TABLE public.sale_items
    ADD CONSTRAINT chk_sale_items_vat_category
    CHECK (
        vat_category IN ('TAXED', 'EXEMPT', 'NOT_TAXED')
    );
-- Validar alícuota.
ALTER TABLE public.sale_items
    ADD CONSTRAINT chk_sale_items_vat_rate
    CHECK (
        vat_rate IN (0, 2.5, 5, 10.5, 21, 27)
    );
-- Exentos y no gravados no generan IVA.
ALTER TABLE public.sale_items
    ADD CONSTRAINT chk_sale_items_vat_exemption
    CHECK (
        vat_category = 'TAXED'
        OR vat_rate = 0
    );
-- Validar importes.
ALTER TABLE public.sale_items
    ADD CONSTRAINT chk_sale_items_amounts
    CHECK (
        net_amount = subtotal - discount_amount
        AND vat_amount = ROUND(net_amount * vat_rate / 100, 2)
        AND total = net_amount + vat_amount
    );
COMMIT;
~~~

Chequeo de la restricción «chk_sale_items_discount» para la relación «sale_items», que su definición sea "CHECK (discount_amount >= 0 AND discount_amount <= subtotal)":

~~~sql
SELECT
 conname AS constraint_name,
 pg_get_constraintdef(oid) AS definition 
FROM
 pg_constraint 
WHERE
 conrelid = 'public.sale_items'::regclass AND
 conname = 'chk_sale_items_discount';
~~~

Responde:

~~~text
     constraint_name     |                definition                 
-------------------------+-------------------------------------------
 chk_sale_items_discount | CHECK ((discount_amount >= (0)::numeric))
(1 fila)
~~~

Entonces la dropeo y la vuelvo a crear:

~~~sql
ALTER TABLE public.sale_items DROP CONSTRAINT chk_sale_items_discount;
ALTER TABLE public.sale_items ADD CONSTRAINT chk_sale_items_discount CHECK (discount_amount >= 0 AND discount_amount <= subtotal);
ALTER TABLE public.sale_items ADD COLUMN gross_subtotal NUMERIC(14,2) NOT NULL;
~~~

# Código NET 10 de Facturación

## 1. Arquitectura propuesta

Frontend

Formulario de facturación · JavaScript


SalesController

Recibe solicitudes HTTP y devuelve respuestas JSON


SaleService

Validaciones, cálculos, transacciones y reglas comerciales


SaleRepository

Acceso a PostgreSQL mediante Npgsql


PostgreSQL

sales · sale_items · sale_payments · stock_movements


ARCA

Autorización · CAE · comprobantes electrónicos

## 2. Etapas de implementación

| Etapa | Funcionalidad                            |
|-------|------------------------------------------|
| 1     | Modelos y DTO de ventas                  |
| 2     | Repositorio de ventas                    |
| 3     | Servicio de facturación                  |
| 4     | Controller y endpoints REST              |
| 5     | Cálculo de importes e IVA                |
| 6     | Registro de pagos                        |
| 7     | Actualización de stock y movimientos     |
| 8     | Interfaz web de facturación              |
| 9     | Integración con ARCA y obtención del CAE |

## 3. Primera funcionalidad: registrar una venta como borrador

Comenzaría con un endpoint:

~~~http
POST /api/sales
~~~

El frontend enviará los datos de la venta y el backend realizará las siguientes operaciones dentro de una única transacción PostgreSQL:

1. Validar el usuario, el cliente y la sesión de caja, cuando corresponda.
2. Consultar los productos y verificar que estén activos.
3. Obtener los precios de venta vigentes desde PostgreSQL, sin confiar en los precios enviados por el navegador.
4. Calcular los importes de cada artículo, descuentos e IVA.
5. Insertar la cabecera en sales, con status = 'DRAFT'.
6. Insertar los artículos en sale_items, conservando los datos históricos de los productos.
7. Registrar los pagos efectivamente recibidos, si los hubiera.
8. Registrar los movimientos de stock correspondientes.
9. Confirmar la transacción.

Si alguna operación falla, se revierte todo. No debe quedar una venta parcialmente registrada.

Una decisión importante: separaría la creación del borrador de la emisión fiscal. La venta puede guardarse y modificarse mientras esté en DRAFT; recién cuando se solicite emitirla se validarán los datos fiscales y se enviará a ARCA. Una vez autorizada, no se modificarán sus importes ni sus artículos.

## 4. Estructura de archivos inicial

Propongo incorporar:

~~~text
Comercio.Api/
├── Controllers/
│   └── SalesController.cs
├── Models/
│   ├── Sale.cs
│   ├── SaleItem.cs
│   └── SalePayment.cs
├── DTOs/
│   ├── SaleCreateRequest.cs
│   ├── SaleItemRequest.cs
│   └── SalePaymentRequest.cs
├── Repositories/
│   ├── ISaleRepository.cs
│   └── SaleRepository.cs
└── Services/
    ├── ISaleService.cs
    └── SaleService.cs
~~~

Mantendremos los archivos pequeños y con responsabilidades bien delimitadas.

## 5. Para comenzar con el código

Quisiera respetar exactamente la arquitectura que ya funciona en el ABM de productos, especialmente la configuración de Npgsql, el manejo de excepciones y las convenciones de los métodos asíncronos.

Compartime el contenido de estos archivos del módulo de productos:

* ProductsController.cs
* ProductService.cs
* IProductRepository.cs
* ProductRepository.cs
* La clase Product.cs
* La clase o configuración donde inicializás el acceso a PostgreSQL.

Con esos archivos puedo preparar la primera implementación completa de Sales, sin introducir una arquitectura paralela ni modificar lo que ya funciona.

# Estructura de directorios de fuentes

~~~text
Comercio.Api/
│
├── Controllers/
│   └── SalesController.cs
│
├── Models/
│   ├── Sale.cs
│   ├── SaleItem.cs
│   ├── SalePayment.cs
│   │
│   ├── Requests/
│   │   ├── SaleCreateRequest.cs
│   │   ├── SaleItemRequest.cs
│   │   └── SalePaymentRequest.cs
│   │
│   └── Responses/
│       └── SaleResponse.cs
│
├── Repositories/
│   ├── ISaleRepository.cs
│   └── SaleRepository.cs
│
└── Services/
    ├── ISaleService.cs
    ├── SaleService.cs
    └── SaleCalculator.cs
~~~

* backend/Comercio.Api/Controllers/SalesController.cs
* backend/Comercio.Api/Models/Sale.cs
* backend/Comercio.Api/Models/SaleItem.cs
* backend/Comercio.Api/Models/SalePayment.cs
* backend/Comercio.Api/Models/Requests/SaleCreateRequest.cs
* backend/Comercio.Api/Models/Requests/SaleItemRequest.cs
* backend/Comercio.Api/Models/Requests/SalePaymentRequest.cs
* backend/Comercio.Api/Models/Responses/SaleResponse.cs
* backend/Comercio.Api/Repositories/ISaleRepository.cs
* backend/Comercio.Api/Repositories/SaleRepository.cs
* backend/Comercio.Api/Services/ISaleService.cs
* backend/Comercio.Api/Services/SaleService.cs
* backend/Comercio.Api/Services/SaleCalculator.cs

Y si simplemente con crear estos archivos, la compilación de Comercio.sln es suficiente para disponer del módulo de facturación.

Los once archivos corresponden a la primera versión del módulo de facturación. La idea es mantener la misma arquitectura que ya utilizás en el ABM de productos:

Controller → Service → Repository → PostgreSQL

Te detallo qué debería contener cada archivo y, después, qué hace falta para que el módulo funcione realmente.

## 1. Controllers

Controllers/SalesController.cs

Será el punto de entrada HTTP del módulo.

Deberá implementar los siguientes endpoints:

| Método | Ruta                     | Operación                        |
|--------|--------------------------|----------------------------------|
| POST   | /api/sales               | Crear una venta en estado DRAFT. |
| GET    | /api/sales/{id}          | Consultar una venta.             |
| GET    | /api/sales               | Buscar y listar ventas.          |
| PUT    | /api/sales/{id}          | Modificar una venta en borrador. |
| POST   | /api/sales/{id}/payments | Registrar un pago.               |

El controlador recibirá las solicitudes, validará los parámetros básicos, llamará a ISaleService y devolverá las respuestas HTTP correspondientes.

No deberá ejecutar SQL ni calcular importes.

## 2. Models

~~~archivo
Models/Sale.cs
~~~

Representará la cabecera de una venta.

Contendrá las propiedades correspondientes a la tabla sales:

* Id
* CustomerId
* UserId
* CashSessionId
* CustomerName
* CustomerDocumentType
* CustomerDocumentNumber
* CustomerTaxCondition
* CustomerAddress
* SaleType
* PointOfSale
* SaleNumber
* IssueDate
* Status
* ArcaStatus
* Cae
* CaeExpiration
* RelatedSaleId
* Subtotal
* DiscountTotal
* VatTotal
* OtherTaxes
* Total
* CreatedAt

También podrá contener colecciones de artículos y pagos asociados.

~~~archivo
Models/SaleItem.cs
~~~

Representará cada renglón de una venta, correspondiente a sale_items.

Propiedades:

* Id
* SaleId
* ProductId
* Quantity
* UnitPrice
* DiscountAmount
* Subtotal
* ProductCode
* Description
* Unit
* NetAmount
* VatRate
* VatCategory
* VatAmount
* Total
* GrossSubtotal

Es importante que los datos descriptivos y fiscales del producto queden guardados como una fotografía histórica de la operación. Así, una modificación posterior del producto no altera una factura ya emitida.

~~~archivo
Models/SalePayment.cs
~~~

Representará un pago asociado a una venta, correspondiente a sale_payments.

Propiedades:

* Id
* SaleId
* PaymentMethod
* Amount
* PaymentDate
* CashSessionId
* Reference
* UserId

Los pagos serán registros reales de cobros. Una venta a crédito, por ejemplo, podrá existir sin ningún registro en esta tabla.

## 3. DTOs

Los DTOs definirán los datos que el frontend puede enviar al backend. No conviene recibir directamente los modelos de base de datos.

~~~archivo
DTOs/SaleCreateRequest.cs
~~~

Contendrá los datos necesarios para solicitar la creación de una venta:

* Identificador del cliente, si corresponde.
* Datos fiscales del cliente.
* Tipo de comprobante.
* Punto de venta.
* Identificador de la sesión de caja, si corresponde.
* Lista de artículos.
* Lista de pagos iniciales, si los hubiera.

El UserId no debería aceptarse libremente desde el navegador si la aplicación dispone de autenticación: debe obtenerse de la identidad del usuario autenticado.

~~~archivo
DTOs/SaleItemRequest.cs
~~~

Representará un artículo solicitado para incorporar a la venta.

Contendrá:

* ProductId
* Quantity
* DiscountAmount

El backend deberá consultar el producto en PostgreSQL para obtener su código, descripción, unidad, precio vigente y clasificación de IVA.

No debe confiar en el precio ni en los importes fiscales enviados por el navegador.

~~~archivo
DTOs/SalePaymentRequest.cs
~~~

Representará un pago solicitado.

Contendrá:

* PaymentMethod
* Amount
* CashSessionId
* Reference

El usuario que registra el cobro se determinará en el backend.

## 4. Repositories

~~~archivo
Repositories/ISaleRepository.cs
~~~

Definirá las operaciones de acceso a datos que necesita el servicio.

Entre ellas:

~~~cs
Task<Sale?> GetByIdAsync(long id, CancellationToken cancellationToken);
Task<long> CreateAsync(Sale sale, CancellationToken cancellationToken);
Task<bool> UpdateAsync(long id, Sale sale, CancellationToken cancellationToken);
Task<bool> AddPaymentAsync(long saleId, SalePayment payment, CancellationToken cancellationToken);
~~~

También deberá incluir las operaciones auxiliares necesarias para consultar productos, validar referencias y obtener ventas paginadas.

Una consideración importante: la creación de una venta no puede implementarse como una sucesión de operaciones independientes. La inserción de la cabecera, los artículos, los pagos, la actualización del stock y los movimientos de stock deben formar parte de una única transacción.

~~~archivo
Repositories/SaleRepository.cs
~~~

Implementará ISaleRepository utilizando Npgsql y PostgreSQL.

Sus responsabilidades serán:

1. Abrir la conexión mediante la clase Database.
2. Iniciar transacciones PostgreSQL.
3. Consultar los productos y sus precios.
4. Insertar la cabecera en sales.
5. Insertar los artículos en sale_items.
6. Registrar los pagos iniciales en sale_payments.
7. Actualizar el stock de cada producto.
8. Registrar los movimientos en stock_movements.
9. Confirmar la transacción si todo resulta correcto.
10. Revertirla si alguna operación falla.

También deberá controlar la concurrencia para evitar, por ejemplo, vender simultáneamente más unidades de las disponibles.

## 5. Services

~~~archivo
Services/ISaleService.cs
~~~

Definirá las operaciones de negocio que podrá ejecutar el controlador.

Por ejemplo:

~~~cs
Task<Sale?> GetByIdAsync(long id, CancellationToken cancellationToken);
Task<long> CreateAsync(SaleCreateRequest request, CancellationToken cancellationToken);
Task<bool> UpdateAsync(long id, SaleCreateRequest request, CancellationToken cancellationToken);
Task<bool> AddPaymentAsync(long saleId, SalePaymentRequest request, CancellationToken cancellationToken);
~~~

~~~archivo
Services/SaleService.cs
~~~

Contendrá las reglas de negocio de facturación.

Sus responsabilidades principales serán:

* Validar los datos de la solicitud.
* Verificar que los productos existan y estén activos.
* Obtener los precios desde PostgreSQL.
* Calcular los importes de cada artículo.
* Calcular los importes totales de la venta.
* Validar los descuentos.
* Validar los pagos.
* Verificar que el cliente y el usuario sean válidos.
* Controlar las modificaciones de ventas en estado DRAFT.
* Delegar las operaciones transaccionales en el repositorio.

La integración con ARCA no debería mezclarse con este servicio ni con el repositorio. La autorización del comprobante y la obtención del CAE serán una etapa posterior, implementada mediante un servicio independiente.

## 6. ¿Alcanza con crear estos archivos y compilar la solución?

No es suficiente

La compilación de Comercio.sln solamente comprueba que el código sea válido y que las dependencias estén correctamente resueltas. No crea automáticamente un módulo funcional.

Para disponer del módulo de facturación necesitaremos completar estas tareas:

| Tarea                                                         | ¿Es necesaria?                        |
|---------------------------------------------------------------|---------------------------------------|
| Crear los once archivos                                       | Sí                                    |
| Registrar ISaleService y SaleService en Program.cs            | Sí                                    |
| Registrar ISaleRepository y SaleRepository en Program.cs      | Sí                                    |
| Verificar que los modelos coincidan con las tablas existentes | Sí                                    |
| Implementar las transacciones de PostgreSQL                   | Sí                                    |
| Implementar los endpoints y sus validaciones                  | Sí                                    |
| Crear la interfaz de facturación en HTML, CSS y JavaScript    | Sí                                    |
| Probar la creación y consulta de ventas                       | Sí                                    |
| Implementar la integración con ARCA                           | Para emitir comprobantes electrónicos |

Además, hay dos cuestiones de diseño que debemos resolver antes de implementar los cálculos:

### 1. IVA de los productos

La tabla products que tenemos actualmente no contiene vat_rate ni vat_category, aunque sale_items sí contiene ambos campos.

Necesitamos determinar cómo se asignará la condición fiscal de cada producto. Mi recomendación es incorporarla a products, porque distintos alimentos pueden tener tratamientos de IVA diferentes.

### 2. Dirección de los movimientos de stock

En stock_movements, la columna direction todavía admite NULL. Conviene establecerla como NOT NULL después de comprobar que no existen registros nulos.

## 7. Orden de implementación recomendado

Para evitar escribir código que luego haya que modificar por incompatibilidades, propongo este orden:

1. Preparar los modelos y DTOs
   Definir los datos de venta, artículos y pagos, y resolver la clasificación de IVA.

2. Implementar ISaleRepository y SaleRepository
   Resolver primero las operaciones PostgreSQL y las transacciones.

3. Implementar ISaleService y SaleService
   Incorporar las validaciones y los cálculos.

4. Implementar SalesController
   Exponer los endpoints HTTP.

5. Registrar las dependencias y compilar
   Comprobar la integración con el proyecto existente.

6. Crear la interfaz de facturación
   Permitir seleccionar productos, cantidades, descuentos, cliente y medios de pago.

7. Probar el circuito completo
   Crear una venta, verificar sus importes, pagos y movimientos de stock.

8. Incorporar ARCA
   Autorizar comprobantes y almacenar el CAE y su vencimiento.

Mi recomendación: no conviene crear los once archivos con implementaciones provisionales y confiar en que la compilación sea suficiente. Es preferible desarrollarlos en ese orden, respetando las interfaces y convenciones que ya utiliza el módulo de productos.

El siguiente paso sería revisar Product.cs, IProductService.cs, Database.cs y los registros de dependencias de Program.cs, que todavía necesitamos para escribir los archivos con las firmas y tipos exactos de tu proyecto.

# Adaptar el módulo de facturación

## 1. Convenciones confirmadas

| Elemento                    | Convención de tu proyecto      |
|-----------------------------|--------------------------------|
| Namespace de modelos        | Comercio.Api.Models            |
| Namespace de servicios      | Comercio.Api.Services          |
| Namespace de repositorios   | Comercio.Api.Repositories      |
| Namespace de acceso a datos | Comercio.Api.Data              |
| Conexiones PostgreSQL       | Database.OpenConnectionAsync() |
| Acceso a datos              | Npgsql                         |
| Inyección de dependencias   | AddScoped                      |
| Cancelación de operaciones  | CancellationToken              |
| Tipos de importes           | decimal                        |

También confirmo que Database utiliza una única instancia de NpgsqlDataSource, registrada como singleton, y que los repositorios y servicios se registran como scoped.

## 2. Una cuestión importante antes de escribir los archivos

Al revisar Product.cs, observo que actualmente no existen propiedades para almacenar la clasificación fiscal del producto:

~~~cs
public decimal SalePrice { get; set; }

public decimal Stock { get; set; }
~~~

Sin embargo, sale_items ya dispone de:

* vat_rate
* vat_category

Esto significa que necesitamos definir de dónde se obtendrán esos datos al crear una venta.

Mi recomendación es incorporarlos al producto:

~~~cs
public decimal VatRate { get; set; }

public string VatCategory { get; set; } = "TAXED";
~~~

Y agregar las columnas correspondientes a PostgreSQL:

~~~sql
ALTER TABLE public.products
ADD COLUMN vat_rate NUMERIC(5,2) NOT NULL DEFAULT 21,
ADD COLUMN vat_category VARCHAR(15) NOT NULL DEFAULT 'TAXED';
~~~

Después habría que agregar las restricciones CHECK para admitir solamente las tasas y categorías fiscales válidas.

Esto también requerirá adaptar ProductWriteRequest, ProductService y ProductRepository para que el ABM permita consultar y modificar esos datos. No será necesario alterar el funcionamiento del ABM que ya tenés implementado.

## 3. Registro de dependencias del módulo de facturación

Una vez creadas las interfaces y sus implementaciones, agregaremos a Program.cs:

~~~cs
builder.Services.AddScoped<ISaleRepository, SaleRepository>();

builder.Services.AddScoped<ISaleService, SaleService>();
~~~

Mantendremos intactos los registros existentes de productos y categorías.

## 4. Orden de trabajo

Propongo implementar el módulo en archivos pequeños y en este orden:

1. Modelos Sale, SaleItem y SalePayment.
2. Solicitudes SaleCreateRequest, SaleItemRequest y SalePaymentRequest.
3. Interfaz ISaleRepository.
4. Implementación SaleRepository, incluyendo las transacciones.
5. Interfaz ISaleService.
6. Implementación SaleService, incluyendo los cálculos.
7. SalesController.
8. Registros en Program.cs.
9. Compilación y pruebas.

Una sola decisión antes de avanzar: ¿confirmamos que cada producto tendrá su propia tasa y categoría de IVA, almacenadas en products y copiadas a sale_items al registrar la venta?

Es la alternativa que recomiendo para el comercio, porque permite conservar correctamente la información fiscal histórica de cada artículo.

# Codificación de Facturación

Vamos a comenzar con la implementación del módulo de facturación en Comercio.Api, utilizando C# con .NET 10, ASP.NET Core, Npgsql y PostgreSQL 17.12, sin Entity Framework.

Vamos a reutilizar las tablas que ya existen, sin crear tablas duplicadas:

* sales: encabezado de la venta y datos de facturación.
* sale_items: productos, cantidades, precios y discriminación del IVA.
* sale_payments: pagos recibidos.
* stock_movements: movimientos de inventario.

La operación debe ser transaccional: registrar la venta, sus renglones, los pagos y los movimientos de stock como una única operación. Si falla cualquiera de esos pasos, se revierte todo.

También vamos a separar la emisión de la factura electrónica de la registración de la venta. La comunicación con ARCA y la obtención del CAE serán una etapa posterior del flujo, mediante un servicio específico.

## 1. Estructura inicial del módulo

Vamos a incorporar estos archivos:

~~~text
Comercio.Api/
│
├── Controllers/
│   └── SalesController.cs
│
├── Models/
│   ├── Sale.cs
│   ├── SaleItem.cs
│   ├── SalePayment.cs
│   │
│   ├── Requests/
│   │   ├── SaleCreateRequest.cs
│   │   ├── SaleItemRequest.cs
│   │   └── SalePaymentRequest.cs
│   │
│   └── Responses/
│       └── SaleResponse.cs
│
├── Repositories/
│   ├── ISaleRepository.cs
│   └── SaleRepository.cs
│
└── Services/
    ├── ISaleService.cs
    ├── SaleService.cs
    └── SaleCalculator.cs
~~~

Empezaremos por los modelos de entrada y el cálculo de importes. Es importante que el navegador no pueda decidir el precio, el IVA ni los totales: esos valores deben obtenerse de PostgreSQL.

## 2. Modelos de solicitudes

Models/Requests/SaleItemRequest.cs

Cada renglón identifica un producto y su cantidad.

~~~cs
namespace Comercio.Api.Models.Requests;

public sealed class SaleItemRequest
{
    public long ProductId { get; set; }

    public decimal Quantity { get; set; }
}
No incluimos el precio ni el IVA en esta solicitud. El backend los obtendrá de products.
~~~

Models/Requests/SalePaymentRequest.cs

~~~cs
namespace Comercio.Api.Models.Requests;

public sealed class SalePaymentRequest
{
    public string PaymentMethod { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Reference { get; set; }
}
~~~

Los métodos admitidos por la base de datos son:

- CASH
- DEBIT_CARD
- CREDIT_CARD
- TRANSFER
- OTHER

Models/Requests/SaleCreateRequest.cs

~~~cs
using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class SaleCreateRequest
{
    public long? CustomerId { get; set; }

    [Required]
    [StringLength(150)]
    public string CustomerName { get; set; } = string.Empty;

    public short? CustomerDocumentType { get; set; }

    [StringLength(20)]
    public string? CustomerDocumentNumber { get; set; }

    [StringLength(50)]
    public string? CustomerTaxCondition { get; set; }

    [StringLength(200)]
    public string? CustomerAddress { get; set; }

    public long? CashSessionId { get; set; }

    public List<SaleItemRequest> Items { get; set; } = [];

    public List<SalePaymentRequest> Payments { get; set; } = [];
}
~~~

El UserId no se recibe desde el navegador: se obtiene de la identidad autenticada en el backend.

Tampoco incluimos todavía el punto de venta ni el tipo de comprobante en el request. Esos datos deben validarse y obtenerse de la configuración fiscal del comercio, no confiarse al cliente.

### 3. Modelo de cálculo de una línea

Models/SaleItem.cs

~~~cs
namespace Comercio.Api.Models;

public sealed class SaleItem
{
    public long Id { get; set; }

    public long SaleId { get; set; }

    public long ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal Subtotal { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Unit { get; set; } = string.Empty;

    public decimal NetAmount { get; set; }

    public decimal VatRate { get; set; }

    public string VatCategory { get; set; } = string.Empty;

    public decimal VatAmount { get; set; }

    public decimal Total { get; set; }

    public decimal GrossSubtotal { get; set; }
}
~~~

Los campos corresponden a las columnas que ya tenés en public.sale_items.

## 4. Calculador de importes e IVA

Hay una decisión importante que vamos a respetar: products.sale_price representa el precio final con IVA incluido.

Por lo tanto, para cada producto:

<div style="margin: 16px 0; padding: 12px; border: 1px solid #cccccc; border-radius: 6px;">
    <p style="margin: 0 0 10px 0; font-weight: bold;">Cálculo del importe bruto</p>
    <p style="margin: 0;">Importe bruto = Cantidad × Precio unitario</p>
</div>
<div style="margin: 16px 0; padding: 12px; border: 1px solid #cccccc; border-radius: 6px;">
    <p style="margin: 0 0 10px 0; font-weight: bold;">Cálculo del importe neto</p>
    <p style="margin: 0;">Importe neto = Importe bruto ÷ (1 + Tasa de IVA ÷ 100)</p>
</div>
<div style="margin: 16px 0; padding: 12px; border: 1px solid #cccccc; border-radius: 6px;">
    <p style="margin: 0 0 10px 0; font-weight: bold;">Cálculo del importe del IVA</p>
    <p style="margin: 0;">Importe de IVA = Importe neto × Tasa de IVA ÷ 100</p>
</div>
<div style="margin: 16px 0; padding: 12px; border: 1px solid #cccccc; border-radius: 6px;">
    <p style="margin: 0 0 10px 0; font-weight: bold;">Cálculo del importe total</p>
    <p style="margin: 0;">Importe total = Importe neto + Importe de IVA</p>
</div>

Los importes monetarios se redondean a dos decimales, usando MidpointRounding.AwayFromZero, para mantener la correspondencia con ROUND(..., 2) de PostgreSQL.

Services/SaleCalculator.cs

~~~cs
using Comercio.Api.Models;

namespace Comercio.Api.Services;

public static class SaleCalculator
{
    public static SaleItem CalculateItem(
        Product product,
        decimal quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException(
                "La cantidad debe ser mayor que cero."
            );
        }

        if (quantity != decimal.Round(quantity, 3))
        {
            throw new ArgumentException(
                "La cantidad admite hasta tres decimales."
            );
        }

        decimal grossSubtotal = RoundMoney(
            quantity * product.SalePrice
        );

        decimal vatRate = product.VatRate;

        decimal netAmount = RoundMoney(
            grossSubtotal / (1m + vatRate / 100m)
        );

        decimal vatAmount = RoundMoney(
            netAmount * vatRate / 100m
        );

        decimal total = netAmount + vatAmount;

        return new SaleItem
        {
            ProductId = product.Id,

            Quantity = quantity,

            UnitPrice = product.SalePrice,

            DiscountAmount = 0m,

            GrossSubtotal = grossSubtotal,

            Subtotal = netAmount,

            NetAmount = netAmount,

            VatRate = vatRate,

            VatCategory = product.VatCategory,

            VatAmount = vatAmount,

            Total = total,

            ProductCode = product.Code,

            Description = product.Name,

            Unit = product.Unit
        };
    }

    public static decimal RoundMoney(decimal amount)
    {
        return decimal.Round(
            amount,
            2,
            MidpointRounding.AwayFromZero
        );
    }
}
~~~

En esta primera etapa dejamos el descuento en cero. Lo incorporaremos después, definiendo explícitamente cómo se distribuye entre el neto y el IVA para que los importes coincidan con las restricciones de PostgreSQL y los requerimientos de ARCA.

### El archivo C# SaleCalculator.cs, ¿estará en el directorio: backend/Comercio.Api/Services/Services/, o en backend/Comercio.Api/Services/, donde están las Interfaces de Product y Category?

Debe estar en:

backend/Comercio.Api/Services/SaleCalculator.cs

Es decir, en el mismo directorio donde están IProductService.cs y ICategoryService.cs.

No hace falta crear otro directorio Services/Services/.

El namespace también debe ser:

namespace Comercio.Api.Services;

Como SaleCalculator es una clase estática, no necesita registrarse en Program.cs mediante inyección de dependencias. Se utiliza directamente desde SaleService:

var item = SaleCalculator.CalculateItem(product, quantity);

Así mantenemos una estructura sencilla y coherente con la arquitectura actual.

## 5. Ejemplo de cálculo

Supongamos un producto con:

* Precio de venta: $1.210,00.
* IVA: 21 %.
* Cantidad: 2.

<div style="margin: 16px 0;">
    <p style="margin: 0 0 10px 0; font-weight: bold;">Ejemplo de una línea de venta</p>
    <table style="width: 100%; border-collapse: collapse; text-align: left;">
        <thead>
            <tr>
                <th style="padding: 8px; border: 1px solid #cccccc; background-color: #f2f2f2;">Concepto</th>
                <th style="padding: 8px; border: 1px solid #cccccc; background-color: #f2f2f2; text-align: right;">Importe</th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td style="padding: 8px; border: 1px solid #cccccc;">Precio unitario (IVA incluido)</td>
                <td style="padding: 8px; border: 1px solid #cccccc; text-align: right;">$1.210,00</td>
            </tr>
            <tr>
                <td style="padding: 8px; border: 1px solid #cccccc;">Cantidad</td>
                <td style="padding: 8px; border: 1px solid #cccccc; text-align: right;">2</td>
            </tr>
            <tr>
                <td style="padding: 8px; border: 1px solid #cccccc;">Importe bruto</td>
                <td style="padding: 8px; border: 1px solid #cccccc; text-align: right;">$2.420,00</td>
            </tr>
            <tr>
                <td style="padding: 8px; border: 1px solid #cccccc;">Neto gravado</td>
                <td style="padding: 8px; border: 1px solid #cccccc; text-align: right;">$2.000,00</td>
            </tr>
            <tr>
                <td style="padding: 8px; border: 1px solid #cccccc;">IVA 21 %</td>
                <td style="padding: 8px; border: 1px solid #cccccc; text-align: right;">$420,00</td>
            </tr>
            <tr>
                <td style="padding: 8px; border: 1px solid #cccccc; font-weight: bold;">Total</td>
                <td style="padding: 8px; border: 1px solid #cccccc; text-align: right; font-weight: bold;">$2.420,00</td>
            </tr>
        </tbody>
    </table>
    <p style="margin: 10px 0 0 0; font-size: 0.9em;">El producto tiene un precio de venta de $1.210,00 (IVA incluido),
        una tasa de IVA del 21 % y una cantidad vendida de 2 unidades.</p>
    <p style="margin: 8px 0 0 0; font-size: 0.9em;">Se conservan en <code>sale_items</code> el código, la descripción,
        la unidad y la tasa de IVA del producto al momento de la venta,
        para mantener la información histórica de la factura aunque
        posteriormente se modifiquen los datos del producto.</p>
</div>

El resultado se guarda en sale_items, conservando también el código, la descripción, la unidad y la tasa de IVA que tenía el producto al momento de la venta. De esta forma, una modificación posterior del producto no altera la factura histórica.

## 6. Próxima etapa: persistencia transaccional

El siguiente archivo importante será SaleRepository.cs. Allí implementaremos una transacción PostgreSQL que:

1. Compruebe que los productos existen y están activos.
2. Obtenga sus precios y datos fiscales directamente de products.
3. Calcule los renglones y los totales.
4. Compruebe la disponibilidad de stock.
5. Inserte el encabezado en sales.
6. Inserte los renglones en sale_items.
7. Registre los pagos en sale_payments.
8. Descuente el stock y registre cada salida en stock_movements.
9. Confirme la transacción solamente si todas las operaciones resultan exitosas.

La autorización electrónica mediante ARCA/WSFEv1 será un paso separado, con persistencia del número de comprobante, CAE, vencimiento y respuesta de ARCA.

Antes de escribir el repositorio completo, necesito confirmar un dato de la autenticación: ¿ya tenés implementado el inicio de sesión de usuarios y la obtención del user_id mediante los claims de ASP.NET Core, o todavía no?

Esto determina cómo debe obtenerse el usuario que registra cada venta y evita introducir una dependencia incorrecta en el controlador. 

# Código de la "persistencia transaccional".

La persistencia transaccional debe garantizar que la venta, sus renglones, los pagos y los movimientos de stock se guarden como una sola operación en PostgreSQL.

Esto significa que si falla cualquiera de las operaciones, se revierte toda la transacción. Por ejemplo, si no hay stock suficiente para uno de los productos, no debe quedar registrada una venta parcial.

Vamos a implementarla utilizando Npgsql, sin Entity Framework, y respetando las tablas que ya tenés creadas.

## 1. Interfaz ISaleRepository.cs

Ubicación:

backend/Comercio.Api/Repositories/ISaleRepository.cs

~~~cs
using Comercio.Api.Models.Requests;

namespace Comercio.Api.Repositories;

public interface ISaleRepository
{
    Task<long> CreateAsync(
        SaleCreateRequest request,
        long userId,
        short saleType,
        short pointOfSale,
        CancellationToken cancellationToken = default
    );
}
~~~

Los parámetros userId, saleType y pointOfSale son internos del backend. No deben recibirse como datos confiables del navegador.

## 2. Implementación SaleRepository.cs

Ubicación:

backend/Comercio.Api/Repositories/SaleRepository.cs

El siguiente código implementa el núcleo de la operación transaccional:

~~~cs
using Comercio.Api.Data;
using Comercio.Api.Models;
using Comercio.Api.Models.Requests;
using Comercio.Api.Services;
using Npgsql;
using NpgsqlTypes;

namespace Comercio.Api.Repositories;

public sealed class SaleRepository : ISaleRepository
{
    private readonly Database _database;

    public SaleRepository(Database database)
    {
        _database = database;
    }

    public async Task<long> CreateAsync(
        SaleCreateRequest request,
        long userId,
        short saleType,
        short pointOfSale,
        CancellationToken cancellationToken = default)
    {
        if (request.Items.Count == 0)
        {
            throw new ArgumentException(
                "La venta debe contener al menos un producto."
            );
        }

        if (userId <= 0)
        {
            throw new ArgumentException(
                "El usuario no es válido."
            );
        }

        await using var connection =
            await _database.OpenConnectionAsync(cancellationToken);

        await using var transaction =
            await connection.BeginTransactionAsync(cancellationToken);

        // 1. Obtener los productos y calcular los importes.

        var items = new List<SaleItem>();

        foreach (var requestedItem in request.Items)
        {
            const string productSql = """
                SELECT
                    id,
                    code,
                    name,
                    unit,
                    sale_price,
                    stock,
                    active,
                    vat_rate,
                    vat_category
                FROM products
                WHERE id = @productId
                FOR UPDATE;
                """;

            Product product;

            await using (var command =
                new NpgsqlCommand(
                    productSql,
                    connection,
                    transaction))
            {
                command.Parameters.AddWithValue(
                    "productId",
                    requestedItem.ProductId
                );

                await using var reader =
                    await command.ExecuteReaderAsync(cancellationToken);

                if (!await reader.ReadAsync(cancellationToken))
                {
                    throw new InvalidOperationException(
                        $"No existe el producto {requestedItem.ProductId}."
                    );
                }

                product = new Product
                {
                    Id = reader.GetInt64(0),
                    Code = reader.GetString(1),
                    Name = reader.GetString(2),
                    Unit = reader.GetString(3),
                    SalePrice = reader.GetDecimal(4),
                    Stock = reader.GetDecimal(5),
                    Active = reader.GetBoolean(6),
                    VatRate = reader.GetDecimal(7),
                    VatCategory = reader.GetString(8)
                };
            }

            if (!product.Active)
            {
                throw new InvalidOperationException(
                    $"El producto {product.Name} está inactivo."
                );
            }

            if (product.Stock < requestedItem.Quantity)
            {
                throw new InvalidOperationException(
                    $"Stock insuficiente para {product.Name}."
                );
            }

            // El precio y los datos fiscales proceden de PostgreSQL.

            var item = SaleCalculator.CalculateItem(
                product,
                requestedItem.Quantity
            );

            items.Add(item);
        }

        // 2. Calcular los importes de la cabecera.

        decimal subtotal = items.Sum(x => x.Subtotal);

        decimal discountTotal = items.Sum(x => x.DiscountAmount);

        decimal vatTotal = items.Sum(x => x.VatAmount);

        decimal otherTaxes = 0m;

        decimal total = items.Sum(x => x.Total);

        // 3. Comprobar los pagos.

        decimal paymentTotal = 0m;

        foreach (var payment in request.Payments)
        {
            if (payment.Amount <= 0 ||
                payment.Amount != SaleCalculator.RoundMoney(payment.Amount))
            {
                throw new ArgumentException(
                    "El importe de cada pago debe ser positivo y tener dos decimales."
                );
            }

            paymentTotal += payment.Amount;
        }

        if (paymentTotal > total)
        {
            throw new InvalidOperationException(
                "El importe de los pagos supera el total de la venta."
            );
        }

        // 4. Insertar la cabecera de la venta.

        const string saleSql = """
            INSERT INTO sales
            (
                customer_id,
                user_id,
                cash_session_id,
                customer_name,
                customer_document_type,
                customer_document_number,
                customer_tax_condition,
                customer_address,
                sale_type,
                point_of_sale,
                status,
                arca_status,
                subtotal,
                discount_total,
                vat_total,
                other_taxes,
                total
            )
            VALUES
            (
                @customerId,
                @userId,
                @cashSessionId,
                @customerName,
                @documentType,
                @documentNumber,
                @taxCondition,
                @address,
                @saleType,
                @pointOfSale,
                'ISSUED',
                'PENDING',
                @subtotal,
                @discountTotal,
                @vatTotal,
                @otherTaxes,
                @total
            )
            RETURNING id;
            """;

        long saleId;

        await using (var command =
            new NpgsqlCommand(
                saleSql,
                connection,
                transaction))
        {
            command.Parameters.Add(
                "customerId",
                NpgsqlDbType.Bigint
            ).Value = (object?)request.CustomerId ?? DBNull.Value;

            command.Parameters.AddWithValue("userId", userId);

            command.Parameters.Add(
                "cashSessionId",
                NpgsqlDbType.Bigint
            ).Value = (object?)request.CashSessionId ?? DBNull.Value;

            command.Parameters.AddWithValue(
                "customerName",
                request.CustomerName
            );

            command.Parameters.Add(
                "documentType",
                NpgsqlDbType.Smallint
            ).Value = (object?)request.CustomerDocumentType ?? DBNull.Value;

            command.Parameters.Add(
                "documentNumber",
                NpgsqlDbType.Varchar
            ).Value = (object?)request.CustomerDocumentNumber ?? DBNull.Value;

            command.Parameters.Add(
                "taxCondition",
                NpgsqlDbType.Varchar
            ).Value = (object?)request.CustomerTaxCondition ?? DBNull.Value;

            command.Parameters.Add(
                "address",
                NpgsqlDbType.Varchar
            ).Value = (object?)request.CustomerAddress ?? DBNull.Value;

            command.Parameters.AddWithValue("saleType", saleType);

            command.Parameters.AddWithValue("pointOfSale", pointOfSale);

            command.Parameters.AddWithValue("subtotal", subtotal);

            command.Parameters.AddWithValue(
                "discountTotal",
                discountTotal
            );

            command.Parameters.AddWithValue("vatTotal", vatTotal);

            command.Parameters.AddWithValue("otherTaxes", otherTaxes);

            command.Parameters.AddWithValue("total", total);

            saleId = Convert.ToInt64(
                await command.ExecuteScalarAsync(cancellationToken)
            );
        }

        // 5. Insertar los renglones y descontar el stock.

        foreach (var item in items)
        {
            const string stockSql = """
                UPDATE products
                SET stock = stock - @quantity
                WHERE id = @productId
                  AND active = TRUE
                  AND stock >= @quantity;
                """;

            await using (var command =
                new NpgsqlCommand(
                    stockSql,
                    connection,
                    transaction))
            {
                command.Parameters.AddWithValue(
                    "quantity",
                    item.Quantity
                );

                command.Parameters.AddWithValue(
                    "productId",
                    item.ProductId
                );

                int affectedRows =
                    await command.ExecuteNonQueryAsync(cancellationToken);

                if (affectedRows != 1)
                {
                    throw new InvalidOperationException(
                        $"No fue posible descontar el stock del producto {item.ProductCode}."
                    );
                }
            }

            const string itemSql = """
                INSERT INTO sale_items
                (
                    sale_id,
                    product_id,
                    quantity,
                    unit_price,
                    discount_amount,
                    subtotal,
                    product_code,
                    description,
                    unit,
                    net_amount,
                    vat_rate,
                    vat_category,
                    vat_amount,
                    total,
                    gross_subtotal
                )
                VALUES
                (
                    @saleId,
                    @productId,
                    @quantity,
                    @unitPrice,
                    @discountAmount,
                    @subtotal,
                    @productCode,
                    @description,
                    @unit,
                    @netAmount,
                    @vatRate,
                    @vatCategory,
                    @vatAmount,
                    @total,
                    @grossSubtotal
                );
                """;

            await using (var command =
                new NpgsqlCommand(
                    itemSql,
                    connection,
                    transaction))
            {
                command.Parameters.AddWithValue("saleId", saleId);
                command.Parameters.AddWithValue("productId", item.ProductId);
                command.Parameters.AddWithValue("quantity", item.Quantity);
                command.Parameters.AddWithValue("unitPrice", item.UnitPrice);
                command.Parameters.AddWithValue("discountAmount", item.DiscountAmount);
                command.Parameters.AddWithValue("subtotal", item.Subtotal);
                command.Parameters.AddWithValue("productCode", item.ProductCode);
                command.Parameters.AddWithValue("description", item.Description);
                command.Parameters.AddWithValue("unit", item.Unit);
                command.Parameters.AddWithValue("netAmount", item.NetAmount);
                command.Parameters.AddWithValue("vatRate", item.VatRate);
                command.Parameters.AddWithValue("vatCategory", item.VatCategory);
                command.Parameters.AddWithValue("vatAmount", item.VatAmount);
                command.Parameters.AddWithValue("total", item.Total);
                command.Parameters.AddWithValue("grossSubtotal", item.GrossSubtotal);

                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            // Registrar el movimiento de salida de stock.

            const string movementSql = """
                INSERT INTO stock_movements
                (
                    product_id,
                    user_id,
                    movement_type,
                    quantity,
                    sale_id,
                    direction
                )
                VALUES
                (
                    @productId,
                    @userId,
                    'SALE',
                    @quantity,
                    @saleId,
                    'OUT'
                );
                """;

            await using (var command =
                new NpgsqlCommand(
                    movementSql,
                    connection,
                    transaction))
            {
                command.Parameters.AddWithValue("productId", item.ProductId);
                command.Parameters.AddWithValue("userId", userId);
                command.Parameters.AddWithValue("quantity", item.Quantity);
                command.Parameters.AddWithValue("saleId", saleId);

                await command.ExecuteNonQueryAsync(cancellationToken);
            }
        }

        // 6. Registrar los pagos.

        foreach (var payment in request.Payments)
        {
            const string paymentSql = """
                INSERT INTO sale_payments
                (
                    sale_id,
                    payment_method,
                    amount,
                    cash_session_id,
                    reference,
                    user_id
                )
                VALUES
                (
                    @saleId,
                    @paymentMethod,
                    @amount,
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

            command.Parameters.AddWithValue("amount", payment.Amount);

            command.Parameters.Add(
                "cashSessionId",
                NpgsqlDbType.Bigint
            ).Value = (object?)request.CashSessionId ?? DBNull.Value;

            command.Parameters.Add(
                "reference",
                NpgsqlDbType.Varchar
            ).Value = (object?)payment.Reference ?? DBNull.Value;

            command.Parameters.AddWithValue("userId", userId);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        // 7. Confirmar todas las operaciones.

        await transaction.CommitAsync(cancellationToken);

        return saleId;
    }
}
~~~

## 3. Registrar el repositorio en Program.cs

Agregá el registro junto a los repositorios existentes:

~~~cs
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
~~~

No hace falta modificar el registro de Database, porque ya está registrado como singleton.

## 4. Qué operaciones quedan protegidas por la transacción

<div style="margin: 16px 0; padding: 16px; border: 1px solid #cccccc; border-radius: 6px;">
    <div style="margin-bottom: 16px;">
        <p style="margin: 0 0 6px 0; font-weight: bold; color: #2563eb;">Inicio</p>
        <p style="margin: 0; font-weight: bold;">BEGIN TRANSACTION</p>
        <p style="margin: 4px 0 0 0; color: #666666; font-size: 0.9em;">Se abre una conexión y comienza la transacción PostgreSQL.</p>
    </div>
    <hr style="border: 0; border-top: 1px solid #cccccc; margin: 12px 0;">
    <ol style="margin: 0; padding-left: 24px;">
        <li style="margin-bottom: 14px;">
            <p style="margin: 0; font-weight: bold;">Leer productos y bloquear filas</p>
            <code>SELECT ... FOR UPDATE</code>
        </li>
        <li style="margin-bottom: 14px;">
            <p style="margin: 0; font-weight: bold;">Calcular importes</p>
            <p style="margin: 4px 0 0 0;">Precio, neto, IVA y total utilizando los datos de PostgreSQL.</p>
        </li>
        <li style="margin-bottom: 14px;">
            <p style="margin: 0; font-weight: bold;">Insertar la cabecera</p>
            <code>INSERT INTO sales</code>
        </li>
        <li style="margin-bottom: 14px;">
            <p style="margin: 0; font-weight: bold;">Insertar los renglones</p>
            <code>INSERT INTO sale_items</code>
        </li>
        <li style="margin-bottom: 14px;">
            <p style="margin: 0; font-weight: bold;">Descontar existencias</p>
            <code>UPDATE products</code>
        </li>
        <li style="margin-bottom: 14px;">
            <p style="margin: 0; font-weight: bold;">Registrar movimientos</p>
            <code>INSERT INTO stock_movements</code>
        </li>
        <li style="margin-bottom: 14px;">
            <p style="margin: 0; font-weight: bold;">Registrar pagos</p>
            <code>INSERT INTO sale_payments</code>
        </li>
    </ol>
    <hr style="border: 0; border-top: 1px solid #cccccc; margin: 12px 0;">
    <div style="margin-top: 12px;">
        <p style="margin: 0 0 6px 0; font-weight: bold; color: #16a34a;">Confirmación</p>
        <p style="margin: 0; font-weight: bold;">COMMIT</p>
        <p style="margin: 4px 0 0 0; color: #666666; font-size: 0.9em;">Se confirman todas las operaciones. Si ocurre una excepción antes del COMMIT, al desecharse la transacción PostgreSQL revierte los cambios pendientes.</p>
    </div>
</div>

## 5. Dos decisiones importantes antes de continuar

Hay dos cuestiones que debemos resolver para integrar correctamente este código:

1. Estado de la venta: el ejemplo utiliza ISSUED, porque al guardar descuenta stock y registra pagos. Si querés que al guardar se cree un borrador DRAFT editable, debemos separar la persistencia del borrador de la confirmación de la venta. No conviene descontar stock definitivamente al guardar un borrador.
2. Configuración fiscal: saleType y pointOfSale se reciben como parámetros internos. Todavía debemos obtenerlos de la configuración del comercio y no del navegador. Para hacerlo correctamente necesitamos conocer las columnas de arca_configuration.

También queda pendiente conectar userId con la identidad autenticada de ASP.NET Core mediante claims, si todavía no implementaste el inicio de sesión.

Una observación: este código es una primera implementación del flujo transaccional; todavía no incluye la validación de una sesión de caja abierta ni la autorización de comprobantes mediante ARCA.

Para seguir sin introducir inconsistencias, primero confirmame: ¿al guardar una venta querés que quede como DRAFT editable o que se confirme como ISSUED, descontando inmediatamente el stock y registrando los pagos?

Al guardar una venta, se confirma inmediatamente como ISSUED. La misma transacción PostgreSQL debe:

1. Crear la cabecera en sales, con status = 'ISSUED'.
2. Registrar todos los renglones en sale_items.
3. Descontar las existencias de products.
4. Registrar las salidas en stock_movements.
5. Registrar los pagos recibidos en sale_payments.
6. Confirmar todas las operaciones mediante COMMIT.

Si falla cualquiera de estos pasos, se revierte la operación completa. No queda una venta emitida sin sus renglones ni un descuento de stock sin su correspondiente venta.

En el código de SaleRepository.cs que te pasé, esto ya está contemplado:

~~~cs
'ISSUED',
'PENDING',
~~~

Es decir:

* sales.status = 'ISSUED': la venta quedó confirmada comercialmente.
* sales.arca_status = 'PENDING': todavía está pendiente la autorización electrónica de ARCA.

Esta separación permite confirmar la operación comercial y luego gestionar la autorización fiscal. La obtención del CAE deberá realizarse mediante el servicio de ARCA y actualizar los datos correspondientes.

Antes de avanzar con SaleService.cs y SalesController.cs, queda un dato importante: ¿ya tenés implementado el inicio de sesión y la obtención de user_id mediante los claims de ASP.NET Core, o todavía no?

Necesitamos ese dato para identificar al usuario que registra la venta sin confiar en un identificador enviado desde el navegador.
