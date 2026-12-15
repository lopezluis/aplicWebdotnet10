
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
