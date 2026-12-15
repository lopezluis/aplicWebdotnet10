# Aplicación Web .NET Core 10.0 "Mercado María Luz"

Escribir una aplicación web para facturación y control de stock de un comercio de alimentos. La aplicación utilizará la base de datos postgresql versión 17.12. El frontend en html5, css3 y javascript. El backend en dotnet para Debian 13.8 versión 10.0.405. Utilizando tecnologías nativas y evitando dependencias innecesarias. La idea es que el proyecto sea modular, eficiente, fácil de mantener y compuesto por archivos pequeños.

Arquitectura cliente-servidor, con PostgreSQL como base de datos y ASP.NET Core 10 como backend.

## 1. Tecnologías

| Componente        | Tecnología                |
|-------------------|---------------------------|
| Sistema operativo | Debian 13.8               |
| Backend           | .NET 10.0.405 / C# / sdk  |
| Base de datos     | PostgreSQL 17.12          |
| Frontend          | HTML5                     |
| Estilos           | CSS3                      |
| Interactividad    | JavaScript ES6+           |
| Comunicación      | HTTP / REST / JSON        |
| Servidor web      | ASP.NET Core Kestrel      |
| Acceso a datos    | Npgsql                    |
| Persistencia      | SQL y migraciones         |

En principio no se utilizará React, Angular, Vue, Bootstrap ni otros frameworks de frontend. El objetivo es mantener el código liviano y tener control directo sobre HTML, CSS y JavaScript.

## 2. Funcionalidades de la aplicación

La aplicación estará dividida en los siguientes módulos.


<div style="border: 1px solid #d1d5db; border-radius: 12px; padding: 12px; display: flex; flex-direction: column; gap: 12px;">
    <h2 style="font-size: 20px; font-weight: 600; margin: 0;">
        Sistema de gestión comercial
    </h2>
    <div style="display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 8px;">
        <!-- Facturación -->
        <div style="background-color: rgba(59, 130, 246, 0.09); border-radius: 8px; padding: 12px; display: flex; flex-direction: column; gap: 4px;">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                <path d="M9.2587 2H14.7413C15.5463 2 16.2106 2 16.7518 2.04419C17.3139 2.09012 17.8306 2.18868 18.316 2.43598C19.0686 2.81947 19.6805 3.43139 20.064 4.18404C20.3113 4.66937 20.4099 5.18608 20.4558 5.74817C20.5 6.28936 20.5 6.95372 20.5 7.75868V21L17 20.2806L15.1247 21.7809L12 20.2806L10.1247 21.7809L7 20.2806L5.1247 21.7809L3.5 21V7.7587C3.5 6.95373 3.5 6.28937 3.54419 5.74817C3.59012 5.18608 3.68868 4.66937 3.93598 4.18404C4.31947 3.43139 4.93139 2.81947 5.68404 2.43598C6.16937 2.18868 6.68608 2.09012 7.24817 2.04419C7.78937 2 8.45373 2 9.2587 2ZM8.5 9H15.5M8.5 13H12.5" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/>
            </svg>
            <p style="font-weight: 600; margin: 0;">
                Facturación
            </p>
            <p style="font-size: 12px; color: #5d5d5d; margin: 0;">
                Ventas, comprobantes, descuentos e impuestos.
            </p>
        </div>
        <!-- Inventario -->
        <div style="background-color: rgba(16, 185, 129, 0.09); border-radius: 8px; padding: 12px; display: flex; flex-direction: column; gap: 4px;">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                <path d="M12.5 3.444a1 1 0 0 0-1 0l-6.253 3.61 6.768 3.807 6.955-3.682-6.47-3.735ZM19.66 9.076 13 12.602v7.666l6.16-3.556a1 1 0 0 0 .5-.867V9.076ZM11 20.268v-7.683L4.34 8.839v7.006a1 1 0 0 0 .5.867L11 20.268Zm-.5-18.557a3 3 0 0 1 3 0l6.66 3.846a3 3 0 0 1 1.5 2.598v7.69a3 3 0 0 1-1.5 2.598L13.5 22.29a3 3 0 0 1-3 0l-6.66-3.846a3 3 0 0 1-1.5-2.598v-7.69a3 3 0 0 1 1.5-2.598L10.5 1.71Z"/>
            </svg>
            <p style="font-weight: 600; margin: 0;">
                Inventario
            </p>
            <p style="font-size: 12px; color: #5d5d5d; margin: 0;">
                Stock, movimientos, ingresos y egresos.
            </p>
        </div>
        <!-- Compras -->
        <div style="background-color: rgba(245, 158, 11, 0.09); border-radius: 8px; padding: 12px; display: flex; flex-direction: column; gap: 4px;">
            <svg width="20" height="20" viewBox="0 0 21 20" fill="currentColor" aria-hidden="true">
                <path d="M7.51667 11.9167C6.3963 11.9167 5.7037 11.387 5.41852 10.3278L3.25926 2.17963C3.19815 1.94537 3.04537 1.83333 2.81111 1.83333H0.916667C0.407407 1.83333 0 1.42593 0 0.916667C0 0.407407 0.407407 0 0.916667 0H2.91296C4.03333 0 4.72593 0.52963 5.01111 1.58889L5.31667 2.75H18.7204C19.7796 2.75 20.35 3.67685 20.1157 4.57315L18.5778 10.3278C18.2926 11.387 17.6 11.9167 16.4796 11.9167H7.51667ZM16.3778 10.0833C16.612 10.0833 16.7648 9.9713 16.8259 9.73704L18.2009 4.58333H5.80556L7.17037 9.73704C7.23148 9.9713 7.38426 10.0833 7.61852 10.0833H16.3778ZM7.79167 19.7083C6.01944 19.7083 4.58333 18.2722 4.58333 16.5C4.58333 14.7278 6.01944 13.2917 7.79167 13.2917C9.56389 13.2917 11 14.7278 11 16.5C11 18.2722 9.56389 19.7083 7.79167 19.7083ZM15.5833 19.7083C13.8111 19.7083 12.375 18.2722 12.375 16.5C12.375 14.7278 13.8111 13.2917 15.5833 13.2917C17.3556 13.2917 18.7917 14.7278 18.7917 16.5C18.7917 18.2722 17.3556 19.7083 15.5833 19.7083Z"/>
            </svg>
            <p style="font-weight: 600; margin: 0;">
                Compras
            </p>
            <p style="font-size: 12px; color: #5d5d5d; margin: 0;">
                Proveedores, compras y recepción de mercadería.
            </p>
        </div>
        <!-- Clientes -->
        <div style="background-color: rgba(139, 92, 246, 0.09); border-radius: 8px; padding: 12px; display: flex; flex-direction: column; gap: 4px;">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                <path d="M7.5 5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5ZM3 7.5a4.5 4.5 0 1 1 9 0 4.5 4.5 0 0 1-9 0ZM17 6a2 2 0 1 0 0 4 2 2 0 0 0 0-4Zm-4 2a4 4 0 1 1 8 0 4 4 0 0 1-8 0Zm-8.96 8.247C3.137 17.048 2.5 18.271 2.5 20a1 1 0 1 1-2 0c0-2.271.862-4.049 2.21-5.248C4.042 13.57 5.788 13 7.5 13s3.459.57 4.79 1.752c1.348 1.2 2.21 2.977 2.21 5.248a1 1 0 1 1-2 0c0-1.729-.638-2.952-1.54-3.753C10.042 15.43 8.788 15 7.5 15s-2.541.43-3.46 1.247Zm15.757-.607c-1.009-.638-2.338-.807-3.526-.472a1 1 0 0 1-.542-1.925c1.695-.478 3.616-.255 5.136.706 1.558.984 2.635 2.707 2.635 5.051a1 1 0 1 1-2 0c0-1.665-.732-2.746-1.703-3.36Z"/>
            </svg>
            <p style="font-weight: 600; margin: 0;">
                Clientes
            </p>
            <p style="font-size: 12px; color: #5d5d5d; margin: 0;">
                Datos, historial y cuentas corrientes.
            </p>
        </div>
        <!-- Estadísticas -->
        <div style="background-color: rgba(236, 72, 153, 0.09); border-radius: 8px; padding: 12px; display: flex; flex-direction: column; gap: 4px;">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                <path d="M12 16v5"/>
                <path d="M16 14v7"/>
                <path d="M20 10v11"/>
                <path d="m22 3-8.646 8.646a.5.5 0 0 1-.708 0L9.354 8.354a.5.5 0 0 0-.707 0L2 15"/>
                <path d="M4 18v3"/>
                <path d="M8 14v7"/>
            </svg>
            <p style="font-weight: 600; margin: 0;">
                Estadísticas
            </p>
            <p style="font-size: 12px; color: #5d5d5d; margin: 0;">
                Ventas, rentabilidad y existencias.
            </p>
        </div>
        <!-- Configuración -->
        <div style="background-color: rgba(100, 116, 139, 0.09); border-radius: 8px; padding: 12px; display: flex; flex-direction: column; gap: 4px;">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                <path d="M11.568 3.5a1 1 0 0 0-.863.494l-.811 1.381A3.001 3.001 0 0 1 7.33 6.856l-1.596.013a1 1 0 0 0-.858.501l-.439.761a1 1 0 0 0-.004.992l.792 1.4a3 3 0 0 1 0 2.954l-.792 1.4a1 1 0 0 0 .004.992l.439.76a1 1 0 0 0 .858.502l1.596.013a3 3 0 0 1 2.564 1.48l.811 1.382a1 1 0 0 0 .863.494h.87a1 1 0 0 0 .862-.494l.812-1.381a3.001 3.001 0 0 1 2.563-1.481l1.596-.013a1 1 0 0 0 .86-.501l.438-.761a1 1 0 0 0 .004-.992l-.793-1.4a3 3 0 0 1 0-2.954l.793-1.4a1 1 0 0 0-.004-.992l-.439-.76a1 1 0 0 0-.858-.502l-1.597-.013a3 3 0 0 1-2.563-1.48L13.3 3.993a1 1 0 0 0-.862-.494h-.87Z"/>
                <path d="M12.003 10.5a1.5 1.5 0 1 0 0 3 1.5 1.5 0 0 0 0-3Z"/>
            </svg>
            <p style="font-weight: 600; margin: 0;">
                Configuración
            </p>
            <p style="font-size: 12px; color: #5d5d5d; margin: 0;">
                Usuarios, permisos y parámetros.
            </p>
        </div>
    </div>
</div>

## 3. Organización de los archivos

Los archivos del proyecto no serán monolíticos. Cada funcionalidad tendría sus propios archivos, con responsabilidades específicas.

La estructura inicial será:

~~~text
comercio/
│
├── backend/
│   ├── Comercio.csproj
│   ├── Program.cs
│   ├── appsettings.json
│   │
│   ├── Data/
│   │   └── Database.cs
│   │
│   ├── Models/
│   │   ├── Product.cs
│   │   ├── Customer.cs
│   │   ├── Supplier.cs
│   │   ├── Sale.cs
│   │   ├── SaleItem.cs
│   │   └── StockMovement.cs
│   │
│   ├── Repositories/
│   │   ├── ProductRepository.cs
│   │   ├── CustomerRepository.cs
│   │   └── SaleRepository.cs
│   │
│   ├── Services/
│   │   ├── ProductService.cs
│   │   ├── StockService.cs
│   │   └── SaleService.cs
│   │
│   └── Controllers/
│       ├── ProductController.cs
│       ├── CustomerController.cs
│       ├── StockController.cs
│       └── SaleController.cs
│
├── database/
│   ├── schema.sql
│   └── initial-data.sql
│
└── frontend/
    ├── index.html
    │
    ├── css/
    │   ├── main.css
    │   ├── layout.css
    │   └── forms.css
    │
    ├── js/
    │   ├── app.js
    │   ├── api.js
    │   ├── products.js
    │   ├── customers.js
    │   ├── stock.js
    │   └── sales.js
    │
    └── views/
        ├── dashboard.html
        ├── products.html
        ├── customers.html
        ├── stock.html
        └── sales.html
~~~

Esta estructura permite ampliar el proyecto sin tener que modificar archivos que no correspondan a cada funcionalidad.

## 4. Diseño inicial de la base de datos

PostgreSQL tendrá las siguientes tablas principales:

| Tabla           | Finalidad                 |
|-----------------|---------------------------|
| users           | Usuarios del sistema      |
| roles           | Perfiles y permisos       |
| products        | Productos comercializados |
| categories      | Categorías de alimentos   |
| customers       | Clientes                  |
| suppliers       | Proveedores               |
| purchases       | Compras                   |
| purchase_items  | Detalles de compras       |
| sales           | Ventas                    |
| sale_items      | Detalles de ventas        |
| stock           | Existencias               |
| stock_movements | Historial de movimientos  |
| payments        | Pagos y cobros            |
| cash_registers  | Cajas                     |
| cash_movements  | Movimientos de caja       |

El stock no debería modificarse directamente desde la pantalla de facturación. Cada operación debe generar un movimiento de inventario, y las operaciones de venta y actualización de existencias deben ejecutarse dentro de una transacción PostgreSQL.

Esto evita inconsistencias si ocurre un error durante una venta.

## 5. Características específicas para un comercio de alimentos

Conviene contemplar desde el principio:

* Productos vendidos por unidad, kilogramo, litro o fracción.
* Productos con código de barras.
* Productos con vencimiento.
* Lotes y fechas de vencimiento.
* Control de stock mínimo.
* Diferentes precios de venta.
* Actualización de costos y precios.
* Descuentos por producto y por operación.
* Historial de precios.
* Devoluciones y anulaciones.

También recomiendo utilizar NUMERIC en PostgreSQL para los importes monetarios y las cantidades fraccionarias, evitando errores de precisión de punto flotante.

## 6. Etapas de desarrollo

Para que podamos construir y probar el sistema progresivamente, propongo este orden:

1. Infraestructura: crear el proyecto .NET, configurar PostgreSQL y establecer la conexión.
2. Base de datos: implementar las tablas, relaciones, índices y restricciones.
3. Frontend: desarrollar la estructura visual, navegación y componentes comunes.
4. Productos: altas, bajas, modificaciones, consultas y códigos de barras.
5. Inventario: entradas, salidas, ajustes y vencimientos.
6. Clientes y proveedores: administración de sus datos.
7. Ventas y facturación: registro de operaciones, cálculos y comprobantes.
8. Compras: recepción de mercadería y actualización de stock.
9. Caja: cobros, pagos, cierres y arqueos.
10. Informes: estadísticas, ventas y control de inventario.

## 7. Facturación

Facturación electrónica argentina

Integración con ARCA, emisión de comprobantes y obtención de CAE.

## 8. Instalación

Un único comercio

Una caja, con control centralizado de ventas, compras y stock.

## 9. Integración con ARCA

La emisión electrónica se realizará mediante el servicio web WSFEv1 (Web Service de Factura Electrónica).

El proceso será:

1. El usuario prepara la venta.
2. El backend valida los productos, cantidades, precios e impuestos.
3. Se registra la operación en PostgreSQL.
4. El backend solicita el CAE a ARCA.
5. Se almacena el CAE y su fecha de vencimiento.
6. Se genera el comprobante electrónico para imprimir o guardar.

La comunicación con ARCA se realizará exclusivamente desde el backend. Las credenciales y certificados nunca estarán expuestos al navegador.

La documentación oficial de ARCA identifica WSFEv1 como el servicio para emitir comprobantes A, B, C y M mediante CAE. También proporciona un entorno separado de homologación para realizar las pruebas.

Utilizaremos inicialmente WSFEv1, que resulta adecuado para nuestro comercio: permite facturar productos sin transmitir el detalle individual de los artículos a ARCA. El detalle sí quedará registrado en nuestra base de datos.

Documentación oficial: ARCA – Webservices de factura electrónica.

## 10. Arquitectura definitiva

~~~text
                    NAVEGADOR
                        |
                 HTML5 / CSS3
                   JavaScript
                        |
                    HTTP/JSON
                        |
                 ASP.NET Core 10
                        |
          +-------------+-------------+
          |             |             |
       Ventas        Inventario    Compras
          |             |             |
          +-------------+-------------+
                        |
                    PostgreSQL
                     17.12
                        |
                 Servicio ARCA
                        |
              +---------+---------+
              |                   |
            WSAA                WSFEv1
         Autenticación       Facturación
              |                   |
              +---------+---------+
                        |
                       ARCA
                        |
                  CAE autorizado
~~~

## 11. Organización del backend para ARCA

Agregaremos un módulo independiente:

~~~text
backend/
│
├── Arca/
│   ├── ArcaConfiguration.cs
│   ├── ArcaAuthentication.cs
│   ├── ArcaTicket.cs
│   ├── ArcaInvoice.cs
│   ├── ArcaResponse.cs
│   └── ArcaService.cs
│
├── Services/
│   ├── SaleService.cs
│   └── StockService.cs
│
└── Controllers/
    └── InvoiceController.cs
~~~

La autenticación WSAA requiere un certificado digital y genera un ticket de acceso para consumir WSFEv1. El ticket tiene una duración de 12 horas.

## 12. Consideraciones para PostgreSQL

Incorporaremos a la tabla sales los siguientes campos:

| Campo             | Tipo PostgreSQL | Finalidad              |
|-------------------|-----------------|------------------------|
| invoice_type      | SMALLINT        | Tipo de factura        |
| invoice_number    | INTEGER         | Número de comprobante  |
| point_of_sale     | SMALLINT        | Punto de venta         |
| cae               | VARCHAR(14)     | Código de autorización |
| cae_expiration    | DATE            | Vencimiento del CAE    |
| arca_status       | VARCHAR(20)     | Estado de autorización |
| arca_response     | JSONB           | Respuesta de ARCA      |

También tendremos una tabla cash_register para representar la única caja del comercio.

Importante: la emisión debe contemplar interrupciones de comunicación. Si ARCA recibe una solicitud pero se pierde la respuesta, antes de repetirla debemos consultar el comprobante para evitar duplicar una factura. La autorización externa y la transacción local requieren un tratamiento coordinado.

## 13. Primera etapa de implementación

Mi propuesta es comenzar con una versión funcional pequeña:

1. Crear la solución .NET 10.
2. Configurar Npgsql y PostgreSQL.
3. Crear el esquema inicial de la base de datos.
4. Implementar la configuración de ARCA.
5. Implementar la autenticación WSAA.
6. Probar la comunicación con WSFEv1 en homologación.

Todavía no emitiremos comprobantes reales. Primero verificaremos toda la comunicación con el ambiente de pruebas.

¿El comercio tiene CUIT, condición frente al IVA y punto de venta habilitado para facturación electrónica?

# Implementación

## Database

La estructura contempla productos, clientes, proveedores, ventas, detalle de ventas, compras, inventario, movimientos de stock, caja y usuarios. También deja preparada la información necesaria para integrar posteriormente la facturación electrónica con ARCA.

### 1. database/schema.sql

Este archivo crea las tablas, relaciones, restricciones, índices y secuencias necesarias.

~~~sql

-- ============================================================
-- Sistema de gestión comercial
-- Base de datos: PostgreSQL 17
-- Archivo: schema.sql
-- ============================================================

BEGIN;

-- ============================================================
-- 1. USUARIOS
-- ============================================================

CREATE TABLE users (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username        VARCHAR(50) NOT NULL UNIQUE,
    password_hash   VARCHAR(255) NOT NULL,
    full_name       VARCHAR(120) NOT NULL,
    active          BOOLEAN NOT NULL DEFAULT TRUE,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================
-- 2. CLIENTES
-- ============================================================

CREATE TABLE customers (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name            VARCHAR(150) NOT NULL,
    document_type   VARCHAR(10),
    document_number VARCHAR(20),
    tax_condition   VARCHAR(30),
    address         VARCHAR(200),
    phone           VARCHAR(30),
    email           VARCHAR(120),
    active          BOOLEAN NOT NULL DEFAULT TRUE,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_customers_name
    ON customers (name);

CREATE INDEX idx_customers_document
    ON customers (document_type, document_number);

-- ============================================================
-- 3. PROVEEDORES
-- ============================================================

CREATE TABLE suppliers (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name            VARCHAR(150) NOT NULL,
    tax_id          VARCHAR(20),
    address         VARCHAR(200),
    phone           VARCHAR(30),
    email           VARCHAR(120),
    active          BOOLEAN NOT NULL DEFAULT TRUE,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_suppliers_name
    ON suppliers (name);

-- ============================================================
-- 4. CATEGORÍAS DE PRODUCTOS
-- ============================================================

CREATE TABLE categories (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name            VARCHAR(80) NOT NULL UNIQUE,
    description     VARCHAR(250),
    active          BOOLEAN NOT NULL DEFAULT TRUE
);

-- ============================================================
-- 5. PRODUCTOS
-- ============================================================

CREATE TABLE products (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    category_id     BIGINT REFERENCES categories(id),
    code            VARCHAR(40) NOT NULL UNIQUE,
    barcode         VARCHAR(50) UNIQUE,
    name            VARCHAR(150) NOT NULL,
    description     VARCHAR(300),
    unit            VARCHAR(20) NOT NULL DEFAULT 'unidad',
    purchase_price  NUMERIC(14,4) NOT NULL DEFAULT 0,
    sale_price      NUMERIC(14,4) NOT NULL DEFAULT 0,
    stock           NUMERIC(14,3) NOT NULL DEFAULT 0,
    min_stock       NUMERIC(14,3) NOT NULL DEFAULT 0,
    active          BOOLEAN NOT NULL DEFAULT TRUE,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT chk_products_purchase_price
        CHECK (purchase_price >= 0),

    CONSTRAINT chk_products_sale_price
        CHECK (sale_price >= 0),

    CONSTRAINT chk_products_stock
        CHECK (stock >= 0),

    CONSTRAINT chk_products_min_stock
        CHECK (min_stock >= 0)
);

CREATE INDEX idx_products_name
    ON products (name);

CREATE INDEX idx_products_category
    ON products (category_id);

-- ============================================================
-- 6. CAJA
-- ============================================================

CREATE TABLE cash_register (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name            VARCHAR(50) NOT NULL,
    active          BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE cash_sessions (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    cash_register_id BIGINT NOT NULL REFERENCES cash_register(id),
    opened_by       BIGINT NOT NULL REFERENCES users(id),
    closed_by       BIGINT REFERENCES users(id),
    opened_at       TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    closed_at       TIMESTAMPTZ,
    opening_amount  NUMERIC(14,2) NOT NULL DEFAULT 0,
    closing_amount  NUMERIC(14,2),
    status          VARCHAR(15) NOT NULL DEFAULT 'OPEN',

    CONSTRAINT chk_cash_sessions_status
        CHECK (status IN ('OPEN', 'CLOSED')),

    CONSTRAINT chk_cash_sessions_amount
        CHECK (opening_amount >= 0)
);

-- Impide que haya dos sesiones abiertas para una misma caja.
CREATE UNIQUE INDEX uq_cash_sessions_open
    ON cash_sessions (cash_register_id)
    WHERE status = 'OPEN';

-- ============================================================
-- 7. COMPRAS
-- ============================================================

CREATE TABLE purchases (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    supplier_id     BIGINT NOT NULL REFERENCES suppliers(id),
    user_id         BIGINT NOT NULL REFERENCES users(id),
    purchase_date   TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    document_type   VARCHAR(20),
    document_number VARCHAR(30),
    subtotal        NUMERIC(14,2) NOT NULL DEFAULT 0,
    tax_amount      NUMERIC(14,2) NOT NULL DEFAULT 0,
    total           NUMERIC(14,2) NOT NULL DEFAULT 0,
    status          VARCHAR(20) NOT NULL DEFAULT 'CONFIRMED',

    CONSTRAINT chk_purchases_status
        CHECK (status IN ('DRAFT', 'CONFIRMED', 'CANCELLED')),

    CONSTRAINT chk_purchases_amounts
        CHECK (subtotal >= 0 AND tax_amount >= 0 AND total >= 0)
);

CREATE TABLE purchase_items (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    purchase_id     BIGINT NOT NULL REFERENCES purchases(id),
    product_id      BIGINT NOT NULL REFERENCES products(id),
    quantity        NUMERIC(14,3) NOT NULL,
    unit_price      NUMERIC(14,4) NOT NULL,
    subtotal        NUMERIC(14,2) NOT NULL,

    CONSTRAINT chk_purchase_items_quantity
        CHECK (quantity > 0),

    CONSTRAINT chk_purchase_items_price
        CHECK (unit_price >= 0)
);

-- ============================================================
-- 8. VENTAS
-- ============================================================

CREATE TABLE sales (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id     BIGINT REFERENCES customers(id),
    user_id         BIGINT NOT NULL REFERENCES users(id),
    cash_session_id BIGINT REFERENCES cash_sessions(id),

    sale_date       TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    subtotal        NUMERIC(14,2) NOT NULL DEFAULT 0,
    discount        NUMERIC(14,2) NOT NULL DEFAULT 0,
    tax_amount      NUMERIC(14,2) NOT NULL DEFAULT 0,
    total           NUMERIC(14,2) NOT NULL DEFAULT 0,

    status          VARCHAR(20) NOT NULL DEFAULT 'CONFIRMED',

    -- Datos de facturación electrónica ARCA.
    invoice_type    SMALLINT,
    point_of_sale   SMALLINT,
    invoice_number  INTEGER,
    cae             VARCHAR(14),
    cae_expiration  DATE,

    arca_status     VARCHAR(20),
    arca_response   JSONB,

    created_at      TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT chk_sales_status
        CHECK (status IN ('DRAFT', 'CONFIRMED', 'CANCELLED')),

    CONSTRAINT chk_sales_amounts
        CHECK (
            subtotal >= 0 AND
            discount >= 0 AND
            tax_amount >= 0 AND
            total >= 0
        ),

    CONSTRAINT chk_sales_arca_status
        CHECK (
            arca_status IS NULL OR
            arca_status IN (
                'PENDING',
                'AUTHORIZED',
                'REJECTED',
                'ERROR'
            )
        )
);

CREATE INDEX idx_sales_date
    ON sales (sale_date);

CREATE INDEX idx_sales_customer
    ON sales (customer_id);

CREATE UNIQUE INDEX uq_sales_invoice
    ON sales (point_of_sale, invoice_type, invoice_number)
    WHERE invoice_number IS NOT NULL;

-- ============================================================
-- 9. DETALLE DE VENTAS
-- ============================================================

CREATE TABLE sale_items (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sale_id         BIGINT NOT NULL REFERENCES sales(id),
    product_id      BIGINT NOT NULL REFERENCES products(id),

    quantity        NUMERIC(14,3) NOT NULL,
    unit_price      NUMERIC(14,4) NOT NULL,
    discount        NUMERIC(14,2) NOT NULL DEFAULT 0,
    subtotal        NUMERIC(14,2) NOT NULL,

    CONSTRAINT chk_sale_items_quantity
        CHECK (quantity > 0),

    CONSTRAINT chk_sale_items_price
        CHECK (unit_price >= 0),

    CONSTRAINT chk_sale_items_discount
        CHECK (discount >= 0)
);

CREATE INDEX idx_sale_items_sale
    ON sale_items (sale_id);

CREATE INDEX idx_sale_items_product
    ON sale_items (product_id);

-- ============================================================
-- 10. MOVIMIENTOS DE STOCK
-- ============================================================

CREATE TABLE stock_movements (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    product_id      BIGINT NOT NULL REFERENCES products(id),
    user_id         BIGINT NOT NULL REFERENCES users(id),

    movement_date   TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    movement_type   VARCHAR(20) NOT NULL,
    quantity        NUMERIC(14,3) NOT NULL,

    reference_type  VARCHAR(20),
    reference_id    BIGINT,

    description     VARCHAR(250),

    CONSTRAINT chk_stock_movement_type
        CHECK (
            movement_type IN (
                'PURCHASE',
                'SALE',
                'ADJUSTMENT',
                'RETURN',
                'CANCELLATION'
            )
        ),

    CONSTRAINT chk_stock_movement_quantity
        CHECK (quantity > 0)
);

CREATE INDEX idx_stock_movements_product
    ON stock_movements (product_id, movement_date);

-- ============================================================
-- 11. PAGOS DE VENTAS
-- ============================================================

CREATE TABLE sale_payments (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sale_id         BIGINT NOT NULL REFERENCES sales(id),
    payment_method  VARCHAR(20) NOT NULL,
    amount          NUMERIC(14,2) NOT NULL,
    payment_date    TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT chk_sale_payments_method
        CHECK (
            payment_method IN (
                'CASH',
                'DEBIT_CARD',
                'CREDIT_CARD',
                'TRANSFER',
                'OTHER'
            )
        ),

    CONSTRAINT chk_sale_payments_amount
        CHECK (amount > 0)
);

CREATE INDEX idx_sale_payments_sale
    ON sale_payments (sale_id);

-- ============================================================
-- 12. HISTORIAL DE PRECIOS
-- ============================================================

CREATE TABLE price_history (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    product_id      BIGINT NOT NULL REFERENCES products(id),
    old_price       NUMERIC(14,4) NOT NULL,
    new_price       NUMERIC(14,4) NOT NULL,
    changed_by      BIGINT NOT NULL REFERENCES users(id),
    changed_at      TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_price_history_product
    ON price_history (product_id, changed_at);

-- ============================================================
-- 13. CONFIGURACIÓN ARCA
-- ============================================================

CREATE TABLE arca_configuration (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    environment     VARCHAR(15) NOT NULL,
    cuit            VARCHAR(11) NOT NULL,
    point_of_sale   SMALLINT NOT NULL,
    invoice_type    SMALLINT NOT NULL,

    active          BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT chk_arca_environment
        CHECK (environment IN ('HOMOLOGATION', 'PRODUCTION')),

    CONSTRAINT chk_arca_point_of_sale
        CHECK (point_of_sale > 0)
);

COMMIT;
~~~

### 2. database/initial-data.sql

Este segundo archivo carga los datos iniciales necesarios para comenzar a utilizar el sistema.

No incluye usuarios con contraseñas predeterminadas ni datos fiscales reales. El primer usuario deberá crearse mediante un procedimiento seguro desde el backend.

~~~sql

-- ============================================================
-- Sistema de gestión comercial
-- Archivo: initial-data.sql
-- ============================================================

BEGIN;

-- ============================================================
-- 1. CATEGORÍAS
-- ============================================================

INSERT INTO categories (name, description)
VALUES
    ('Almacén', 'Productos de almacén'),
    ('Bebidas', 'Bebidas con y sin alcohol'),
    ('Lácteos', 'Leche, quesos y derivados'),
    ('Carnicería', 'Carnes y derivados'),
    ('Verdulería', 'Frutas y verduras'),
    ('Limpieza', 'Productos de limpieza'),
    ('Otros', 'Productos varios');

-- ============================================================
-- 2. CAJA
-- ============================================================

INSERT INTO cash_register (name)
VALUES ('Caja principal');

-- ============================================================
-- 3. CONFIGURACIÓN ARCA
-- ============================================================

-- Los valores fiscales deben completarse cuando se configure
-- la integración con ARCA.
--
-- No insertar aquí CUIT ni punto de venta ficticios.
--
-- Ejemplo:
--
-- INSERT INTO arca_configuration (
--     environment,
--     cuit,
--     point_of_sale,
--     invoice_type
-- )
-- VALUES (
--     'HOMOLOGATION',
--     'CUIT_DEL_COMERCIO',
--     1,
--     11
-- );

COMMIT;
~~~

### 3. Crear la base de datos y ejecutar los archivos

Primero creamos la base de datos:

~~~bash
/usr/bin/su postgres --command="createdb comercio"
~~~

Luego ejecutamos ambos scripts:

~~~bash
psql -U postgres -d comercio -f database/schema.sql
psql -U postgres -d comercio -f database/initial-data.sql
~~~

Podés comprobar que se hayan creado las tablas con:

~~~bash
psql -U postgres -d comercio -c "\dt"
~~~
