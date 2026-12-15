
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
