# Contenido de los 2 archivos sql

* schema.sql
* initial-data.sql

A continuación los comandos para presentar en consola el contenido inicial de los dos archivos SQL para el proyecto ComercioLu, utilizando PostgreSQL 17.

La estructura contempla productos, clientes, proveedores, ventas, detalle de ventas, compras, inventario, movimientos de stock, caja y usuarios. También deja preparada la información necesaria para integrar posteriormente la facturación electrónica con ARCA.

1. database/schema.sql

Este archivo crea las tablas, relaciones, restricciones, índices y secuencias necesarias.

~~~bash
cd /home/llopez/Projects/aplicWebdotnet10/database/
cat schema.sql
~~~

2. database/initial-data.sql

Este segundo archivo carga los datos iniciales necesarios para comenzar a utilizar el sistema.

No incluye usuarios con contraseñas predeterminadas ni datos fiscales reales. El primer usuario deberá crearse mediante un procedimiento seguro desde el backend.

~~~bash
cd /home/llopez/Projects/aplicWebdotnet10/database/
cat initial-data.sql
~~~

3. Crear la base de datos y ejecutar los archivos

Primero creamos la base de datos:

~~~bash
/usr/bin/su root --command="/usr/bin/su postgres --command='createdb comercioLu'"
/usr/bin/su root --command="/usr/bin/su postgres --command='/usr/bin/psql --host=192.168.0.100 --port=5432 --dbname=comercioLu --username=postgres'"
~~~

Recordar que el password de postgres está en el depósito de contraseñas. En la base de datos "comercioLu", crear el esquema "devel" para el usuario "llopez". Luego con el segundo comando, conceder permisos al usuario "llopez", para poder ingresar a la base de datos "comercioLu". Finalmente poner al usuario "llopez" como dueño del esquema "devel" en la base "comercioLu":

~~~sql
CREATE SCHEMA devel AUTHORIZATION llopez;
GRANT ALL PRIVILEGES ON SCHEMA devel TO llopez;
ALTER SCHEMA devel OWNER TO llopez;
~~~

Salir del shell de PostgreSQL:

~~~psql
\q
~~~

## Base de datos "comercioLu"

Accedo con el siguiente comando, recordar que la contraseña está en el depósito de contraseñas, ejecutamos ambos scripts:

~~~bash
/usr/lib/postgresql/17/bin/psql --host=192.168.0.100 --port=5432 --username=llopez --password --dbname=comercioLu -f /home/llopez/Projects/aplicWebdotnet10/database/schema.sql
/usr/lib/postgresql/17/bin/psql --host=192.168.0.100 --port=5432 --username=llopez --password --dbname=comercioLu -f /home/llopez/Projects/aplicWebdotnet10/database/initial-data.sql
~~~

Podés comprobar que se hayan creado las tablas con:

~~~bash
/usr/lib/postgresql/17/bin/psql --host=192.168.0.100 --port=5432 --username=llopez --password --dbname=comercioLu -c "\dt"
~~~

Muestra las siguientes 15 líneas:

~~~text
 Esquema |       Nombre       | Tipo  | Dueño  
---------+--------------------+-------+--------
 public  | arca_configuration | tabla | llopez
 public  | cash_register      | tabla | llopez
 public  | cash_sessions      | tabla | llopez
 public  | categories         | tabla | llopez
 public  | customers          | tabla | llopez
 public  | price_history      | tabla | llopez
 public  | products           | tabla | llopez
 public  | purchase_items     | tabla | llopez
 public  | purchases          | tabla | llopez
 public  | sale_items         | tabla | llopez
 public  | sale_payments      | tabla | llopez
 public  | sales              | tabla | llopez
 public  | stock_movements    | tabla | llopez
 public  | suppliers          | tabla | llopez
 public  | users              | tabla | llopez
~~~

4. Algunas decisiones importantes antes de continuar

Esta es una primera versión del esquema, no todavía el diseño definitivo de producción. Hay algunos aspectos que conviene resolver antes de implementar los repositorios y servicios en C#:

1. **Stock**: actualmente products.stock almacena el stock actual y stock_movements registra sus movimientos. Hay que garantizar que ambos se actualicen dentro de una misma transacción.
2. **Facturación ARCA**: conviene agregar una tabla específica para los intentos de emisión y sus respuestas, evitando perder información cuando haya errores de comunicación.
3. **Precios e impuestos**: el esquema todavía no contempla alícuotas de IVA diferenciadas por producto ni el desglose fiscal de cada comprobante.
4. **Lotes y vencimientos**: para un comercio de alimentos es importante incorporar lotes, fechas de vencimiento y cantidades por lote.
5. **Anulaciones y devoluciones**: no conviene eliminar ventas ni movimientos históricos; deben registrarse las operaciones inversas correspondientes.

Recomendación: antes de avanzar con el código C#, hay que revisar y completar el esquema SQL, especialmente el manejo de lotes y vencimientos, IVA y facturación electrónica. Son decisiones que afectan varias tablas y resulta mucho más sencillo resolver ahora que después de implementar la lógica de negocio.

## Mostrar definición u órden sql de una tabla

~~~bash
pg_dump --host=192.168.0.100 --port=5432 --username=llopez --password --dbname=comercioLu --schema-only --table='public.products' --no-owner --no-privileges
pg_dump --host=192.168.0.100 --port=5432 --username=llopez --password --dbname=comercioLu --schema-only --table='public.sales' --no-owner --no-privileges
~~~

Responde:

~~~sql
SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;
SET default_tablespace = '';
SET default_table_access_method = heap;
-- Name: sales; Type: TABLE; Schema: public; Owner: -
CREATE TABLE public.sales (
    id bigint NOT NULL,
    customer_id bigint,
    user_id bigint NOT NULL,
    cash_session_id bigint,
    sale_date timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    subtotal numeric(14,2) DEFAULT 0 NOT NULL,
    discount numeric(14,2) DEFAULT 0 NOT NULL,
    tax_amount numeric(14,2) DEFAULT 0 NOT NULL,
    total numeric(14,2) DEFAULT 0 NOT NULL,
    status character varying(20) DEFAULT 'CONFIRMED'::character varying NOT NULL,
    invoice_type smallint,
    point_of_sale smallint,
    invoice_number integer,
    cae character varying(14),
    cae_expiration date,
    arca_status character varying(20),
    arca_response jsonb,
    created_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    CONSTRAINT chk_sales_amounts CHECK (((subtotal >= (0)::numeric) AND (discount >= (0)::numeric) AND (tax_amount >= (0)::numeric) AND (total >= (0)::numeric))),
    CONSTRAINT chk_sales_arca_status CHECK (((arca_status IS NULL) OR ((arca_status)::text = ANY ((ARRAY['PENDING'::character varying, 'AUTHORIZED'::character varying, 'REJECTED'::character varying, 'ERROR'::character varying])::text[])))),
    CONSTRAINT chk_sales_status CHECK (((status)::text = ANY ((ARRAY['DRAFT'::character varying, 'CONFIRMED'::character varying, 'CANCELLED'::character varying])::text[])))
);
-- Name: sales_id_seq; Type: SEQUENCE; Schema: public; Owner: -
ALTER TABLE public.sales ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.sales_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);
-- Name: sales sales_pkey; Type: CONSTRAINT; Schema: public; Owner: -
ALTER TABLE ONLY public.sales ADD CONSTRAINT sales_pkey PRIMARY KEY (id);
-- Name: idx_sales_customer; Type: INDEX; Schema: public; Owner: -
CREATE INDEX idx_sales_customer ON public.sales USING btree (customer_id);
-- Name: idx_sales_date; Type: INDEX; Schema: public; Owner: -
CREATE INDEX idx_sales_date ON public.sales USING btree (sale_date);
-- Name: uq_sales_invoice; Type: INDEX; Schema: public; Owner: -
CREATE UNIQUE INDEX uq_sales_invoice ON public.sales USING btree (point_of_sale, invoice_type, invoice_number) WHERE (invoice_number IS NOT NULL);
-- Name: sales sales_cash_session_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
ALTER TABLE ONLY public.sales ADD CONSTRAINT sales_cash_session_id_fkey FOREIGN KEY (cash_session_id) REFERENCES public.cash_sessions(id);
-- Name: sales sales_customer_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
ALTER TABLE ONLY public.sales ADD CONSTRAINT sales_customer_id_fkey FOREIGN KEY (customer_id) REFERENCES public.customers(id);
-- Name: sales sales_user_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
ALTER TABLE ONLY public.sales ADD CONSTRAINT sales_user_id_fkey FOREIGN KEY (user_id) REFERENCES public.users(id);
~~~

## Acceder a la base de datos con cliente normal

~~~bash
/usr/lib/postgresql/17/bin/psql --host=192.168.0.100 --port=5432 --username=llopez --password --dbname=comercioLu
/usr/lib/postgresql/17/bin/psql --host=www.luislopez.com.ar --port=5432 --username=llopez --password --dbname=comercioLu
~~~

## Agregar y luego visualizar un producto

~~~sql
INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Almacén'), 'PROD001', '7 790199 000013', 'Harina de trigo', 'Morixe');
SELECT p.id, p.category_id, p.code, p.barcode, p.name, p.description, p.unit, p.purchase_price, p.sale_price, p.stock, p.min_stock, p.active, p.created_at, c.id, c.name, c.description, c.active FROM public.products AS p INNER JOIN public.categories AS c ON p.category_id = c.id;
~~~

## Listado de categorías

~~~sql
SELECT public.categories.id, public.categories.name, public.categories.description, public.categories.active FROM public.categories;
~~~

## Listado de productos

Sin mostrar la etiqueta de la categoría, es decir, sin joinear a la tabla public.categories.

~~~sql
SELECT public.products.id, public.products.category_id, public.products.code, public.products.barcode, public.products.name, public.products.description, public.products.unit, public.products.purchase_price, public.products.sale_price, public.products.stock, public.products.min_stock, public.products.active, public.products.created_at FROM public.products ORDER BY public.products.id;
SELECT products.category_id, public.products.code, public.products.barcode, public.products.name, public.products.description, public.products.unit, public.products.purchase_price, public.products.sale_price, public.products.stock, public.products.min_stock, public.products.active, public.products.created_at FROM public.products ORDER BY public.products.id;
~~~

Mostrando la etiqueta de la categoría, es decir, joineando a la tabla public.categories.

~~~sql
SELECT p.id, p.category_id, p.code, p.barcode, p.name, p.description, p.unit, p.purchase_price, p.sale_price, p.stock, p.min_stock, p.active, p.created_at, c.id, c.name, c.description, c.active FROM public.products AS p INNER JOIN public.categories AS c ON p.category_id = c.id ORDER BY CONCAT(c.name, ' ', p.name);
SELECT c.name AS "Categoría", p.name AS "Producto", p.barcode AS "Código de barras", p.unit AS "Unidad", p.sale_price AS "Precio" FROM public.products AS p INNER JOIN public.categories AS c ON p.category_id = c.id WHERE p.active = TRUE AND c.active = TRUE ORDER BY CONCAT(c.name, ' ', p.name);
~~~

Que el usuario eliminó:

~~~sql
SELECT p.id AS "Identificador", c.name AS "Categoría", p.name AS "Producto", p.unit AS "Unidad", p.sale_price AS "Precio" FROM public.products AS p INNER JOIN public.categories AS c ON p.category_id = c.id WHERE p.active = FALSE OR c.active = FALSE ORDER BY CONCAT(c.name, ' ', p.name);
~~~

Restaurar uno, en este ejemplo el 13, el BEGIN y COMMIT se omiten si no es necesario:

~~~sql
BEGIN;
UPDATE products SET active = TRUE WHERE id = 13;
COMMIT;
~~~

## Tablas posible de productos

| categoría          | código | código de barras | name                                                 | description                                                          |
|--------------------|--------|------------------|------------------------------------------------------|----------------------------------------------------------------------|
| Infusiones         | KRM482 | 7793704000881    | Yerba Mate Playadito Suave 500 g                     | Yerba mate elaborada con palo y bajo contenido de polvo, sin TACC    |
| Infusiones         | QLP915 | 7793704000928    | Yerba Mate Playadito Suave 1 kg                      | Paquete familiar de yerba mate con palo de molienda gruesa, sin TACC |
| Pastas secas       | VNT304 | 7790070336309    | Fideos Matarazzo Spaghetti N° 3 500 g                | Pasta seca larga de sémola de trigo candeal para hervir              |
| Pastas secas       | BXZ741 | 7790070320032    | Fideos Matarazzo Municiones 500 g                    | Pasta seca chica ideal para sopas y guisos cotidianos                |
| Pastas secas       | DGH629 | 7790070336026    | Fideos Lucchetti Tirabuzón 500 g                     | Pasta seca corta en espiral que retiene bien salsas livianas         |
| Aceites            | MFR850 | 7790272001005    | Aceite de Girasol Natura 900 ml                      | Aceite vegetal refinado en botella PET, libre de gluten              |
| Aceites            | TJP193 | 7790060234868    | Aceite Mezcla Cocinero 900 ml                        | Aceite comestible mezcla para cocción diaria y frituras              |
| Condimentos        | WSC567 | 7790072001014    | Sal Fina Celusal Paquete 500 g                       | Sal fina corrediza yodada para mesa y cocina, sin TACC               |
| Conservas          | HNY218 | 7790580221904    | Puré de Tomate Arcor 520 g                           | Puré de tomate en envase tetra para salsas y tucos, sin TACC         |
| Lácteos y untables | ZPL640 | 7790742625304    | Dulce de Leche Clásico La Serenísima 400 g           | Dulce de leche tradicional en pote plástico, sin TACC                |
| Lácteos y untables | RKD809 | 7790742661333    | Alimento Lácteo Bebible Cookies La Serenísima 900 ml | Bebida láctea fortificada con calcio y vitaminas A y D, sin TACC     |
| Bebidas            | GTV376 | 7790895000430    | Gaseosa Coca-Cola Sabor Original 1,5 L               | Bebida sin alcohol gasificada sabor cola en botella descartable      |
| Endulzantes        | CJM412 | 7792540260138    | Azúcar Clásica Ledesma 1 kg                          | Azúcar común tipo A de caña en paquete de papel, sin TACC            |
| Arroz y legumbres  | PQX735 | 7790070431417    | Arroz Parboil Gallo Oro 1 kg                         | Arroz de grano largo parboil en bolsa que no se pasa ni se pega      |
| Harinas            | LBV284 | 7792180004871    | Harina de Trigo Pureza 0000 1 kg                     | Harina ultra refinada para masas finas, tartas y repostería          |
| Harinas            | NTR609 | 7790580138721    | Polenta Instantánea Presto Pronta 730 g              | Harina de maíz precocida de cocción rápida, sin TACC                 |
| Galletitas         | YFK951 | 7790040932609    | Galletitas Merengadas Tripack 279 g                  | Pack de tres paquetes de galletitas dulces rellenas con malvavisco   |
| Galletitas         | SLD318 | 7790040003569    | Galletitas Rex 75 g                                  | Galletitas saladas crocantes tipo snack en paquete individual        |
| Lácteos y untables | MWH846 | 7790580509606    | Mermelada de Frutilla Arcor 454 g                    | Mermelada tradicional en frasco de vidrio, libre de gluten           |
| Lácteos y untables | XPC172 | 7790580509507    | Mermelada de Durazno Arcor 454 g                     | Mermelada dulce de durazno en frasco para desayuno y merienda        |
| Lácteos y untables | FVN523 | 7790580132248    | Mermelada de Ciruela Light Arcor 390 g               | Mermelada reducida en calorías en frasco de vidrio                   |
| Aderezos           | JKR694 | 7794000006072    | Mayonesa Clásica Hellmann's 475 g                    | Aderezo cremoso en envase doypack, sin TACC                          |

~~~sql
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Infusiones'), 'KRM482', '7793704000881', 'Yerba Mate Playadito Suave 500 g', 'Yerba mate elaborada con palo y bajo contenido de polvo, sin TACC');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Infusiones'), 'QLP915', '7793704000928', 'Yerba Mate Playadito Suave 1 kg', 'Paquete familiar de yerba mate con palo de molienda gruesa, sin TACC');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Pastas secas'), 'VNT304', '7790070336309', 'Fideos Matarazzo Spaghetti N° 3 500 g', 'Pasta seca larga de sémola de trigo candeal para hervir');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Pastas secas'), 'BXZ741', '7790070320032', 'Fideos Matarazzo Municiones 500 g', 'Pasta seca chica ideal para sopas y guisos cotidianos');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Pastas secas'), 'DGH629', '7790070336026', 'Fideos Lucchetti Tirabuzón 500 g', 'Pasta seca corta en espiral que retiene bien salsas livianas');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Aceites'), 'MFR850', '7790272001005', 'Aceite de Girasol Natura 900 ml', 'Aceite vegetal refinado en botella PET, libre de gluten');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Aceites'), 'TJP193', '7790060234868', 'Aceite Mezcla Cocinero 900 ml', 'Aceite comestible mezcla para cocción diaria y frituras');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Condimentos'), 'WSC567', '7790072001014', 'Sal Fina Celusal Paquete 500 g', 'Sal fina corrediza yodada para mesa y cocina, sin TACC');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Conservas'), 'HNY218', '7790580221904', 'Puré de Tomate Arcor 520 g', 'Puré de tomate en envase tetra para salsas y tucos, sin TACC');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Lácteos y untables'), 'ZPL640', '7790742625304', 'Dulce de Leche Clásico La Serenísima 400 g', 'Dulce de leche tradicional en pote plástico, sin TACC');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Lácteos y untables'), 'RKD809', '7790742661333', 'Alimento Lácteo Bebible Cookies La Serenísima 900 ml', 'Bebida láctea fortificada con calcio y vitaminas A y D, sin TACC');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Bebidas'), 'GTV376', '7790895000430', 'Gaseosa Coca-Cola Sabor Original 1,5 L', 'Bebida sin alcohol gasificada sabor cola en botella descartable');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Endulzantes'), 'CJM412', '7792540260138', 'Azúcar Clásica Ledesma 1 kg', 'Azúcar común tipo A de caña en paquete de papel, sin TACC');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Arroz y legumbres'), 'PQX735', '7790070431417', 'Arroz Parboil Gallo Oro 1 kg', 'Arroz de grano largo parboil en bolsa que no se pasa ni se pega');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Harinas'), 'LBV284', '7792180004871', 'Harina de Trigo Pureza 0000 1 kg', 'Harina ultra refinada para masas finas, tartas y repostería');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Harinas'), 'NTR609', '7790580138721', 'Polenta Instantánea Presto Pronta 730 g', 'Harina de maíz precocida de cocción rápida, sin TACC');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Galletitas'), 'YFK951', '7790040932609', 'Galletitas Merengadas Tripack 279 g', 'Pack de tres paquetes de galletitas dulces rellenas con malvavisco');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Galletitas'), 'SLD318', '7790040003569', 'Galletitas Rex 75 g', 'Galletitas saladas crocantes tipo snack en paquete individual');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Lácteos y untables'), 'MWH846', '7790580509606', 'Mermelada de Frutilla Arcor 454 g', 'Mermelada tradicional en frasco de vidrio, libre de gluten');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Lácteos y untables'), 'XPC172', '7790580509507', 'Mermelada de Durazno Arcor 454 g', 'Mermelada dulce de durazno en frasco para desayuno y merienda');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Lácteos y untables'), 'FVN523', '7790580132248', 'Mermelada de Ciruela Light Arcor 390 g', 'Mermelada reducida en calorías en frasco de vidrio');COMMIT;
BEGIN;INSERT INTO public.products (category_id, code, barcode, name, description) VALUES ((SELECT public.categories.id FROM public.categories WHERE public.categories.name = 'Aderezos'), 'JKR694', '7794000006072', 'Mayonesa Clásica Hellmann''s 475 g', 'Aderezo cremoso en envase doypack, sin TACC');COMMIT;
~~~

En caso de un error el:

~~~sql
ROLLBACK;
~~~

es automático.

## ¿Existe categoría?

~~~sql
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Almacén', 'Productos de almacén' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Almacén');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Infusiones', 'Productos para preparar infisiones' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Infusiones');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Pastas secas', 'Fideos en paquete' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Pastas secas');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Aceites', 'Productos para freir, lubricar o aderezar' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Aceites');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Condimentos', 'Productos para sazonar' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Condimentos');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Conservas', 'Alimentos con vencimientos lejanos' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Conservas');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Lácteos y untables', 'Alimentos no sólidos para desayunar o merendar' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Lácteos y untables');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Bebidas', 'Líquidos para hidratar o alcoholicos' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Bebidas');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Endulzantes', 'Edsulcorantes para bebidas' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Endulzantes');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Arroz y legumbres', 'Alimentos de acompañamienmto o guarnición' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Arroz y legumbres');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Harinas', 'Ingrediente para eleboración de masas' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Harinas');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Galletitas', 'Alimentos sólidos para desayunar o merendar' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Galletitas');COMMIT;
BEGIN;INSERT INTO public.categories (name, description) SELECT 'Aderezos', 'Condimentos para sazonar comidas' WHERE NOT EXISTS (SELECT 1 FROM public.categories WHERE public.categories.name = 'Aderezos');COMMIT;
~~~

## Cambiar el nombre de campo

Quiero cambiar el nombre del campo "reference_id" de la tabla "public.stock_movements", para que se llame "purchase_id".

~~~sql
ALTER TABLE public.stock_movements RENAME COLUMN reference_id TO purchase_id;
~~~

## Eliminar espacios en campo

Test primero:

~~~sql
SELECT REPLACE(barcode, ' ', '') AS barcode FROM public.products;
~~~

Actualizar después:

~~~sql
UPDATE public.products SET barcode = REPLACE(barcode, ' ', '');
~~~

## Generales

Quierys:

~~~sql
-- Lista básica de productos
SELECT
 c.name AS "Categoría",
 p.code AS "Código", 
 p.barcode AS "Código de barras", 
 p.name AS "Nombre", 
 p.description AS "Descripción", 
 p.unit AS "Unidad", 
 p.purchase_price AS "Precio de compra", 
 p.sale_price AS "Precio de venta", 
 p.min_stock AS "Existencia mínima", 
 p.vat_rate AS "Tasa de IVA", 
 p.vat_category AS "Categoría de IVA" 
FROM
 public.products AS p 
INNER JOIN
 public.categories AS c ON p.category_id = c.id 
WHERE
 p.active = TRUE AND
 c.active = TRUE 
ORDER BY
 CONCAT(c.name, ' ', p.name);
-- Creación de cajero
-- Primero ejecutar `GenHash/bin/Release/net10.0/linux-x64/publish/GenHash 'caja@luislopez.com.ar' '¡Cobrador01!'` para obtener el valor a establecer en password_hash, luego copiarlo y pegarlo en el segundo VALUES:
INSERT INTO public.users (username, password_hash, full_name) VALUES ('caja@luislopez.com.ar', 'AQAAAAIAAYagAAAAEJNBfmN2jV+B3TEkeRftLwdhVxee/z87oHcKQhRXJ1CyLm+1bmSOoyNtHdiU12Z99A==', 'Luis');
-- Ver cajeros
SELECT id AS "Identificador", username AS "Usuario", full_name AS "Nombre completo", created_at AS "Fecha creación" FROM public.users WHERE active = TRUE ORDER BY full_name;
-- Ver el estado de una caja
SELECT
 id,
 cash_register_id,
 opened_by,
 opened_at,
 opening_amount,
 status
FROM
 public.cash_sessions
ORDER BY
 id DESC
LIMIT 5;
-- Ver el Stock actual y la Existencia mínima de todos los productos
SELECT
 p.barcode AS "Código de barras",
 p.name AS "Nombre",
 p.stock AS "Stock actual",
 p.min_stock AS "Existencia mínima" 
FROM
 public.products AS p 
WHERE
 p.active = TRUE 
ORDER BY
 CONCAT(p.category_id, p.name);
-- Establecer stock a un producto, en el siguiente query, establecemos 5 unidades al pruducto 'Aceite Mezcla Cocinero'
UPDATE public.products SET stock = 5 WHERE barcode = '7790070225023';
-- Ver los precios de compra y los de venta de todos los productos
SELECT
 p.barcode AS "Código de barras",
 p.name AS "Nombre",
 p.purchase_price AS "Precio de compra",
 p.sale_price AS "Precio de venta" 
FROM
 public.products AS p 
WHERE
 p.active = TRUE 
ORDER BY
 CONCAT(p.category_id, p.name);
-- Estavlecer los precios de compra y venta de un productro, en este ejemplo, 'Fideos Lucchetti Tirabuzón 500 g'
UPDATE public.products SET purchase_price = 525.45, sale_price = 950.64 WHERE barcode = '7790070336026';
-- Lista de productos con
-- Lista básica de productos que tengan precio de venta y stock
SELECT
 c.name AS "Categoría",
 p.name AS "Nombre", 
 p.barcode AS "Código de barras", 
 p.unit AS "Unidad", 
 p.purchase_price AS "Precio de compra", 
 p.sale_price AS "Precio de venta", 
 p.stock AS "Stock actual",
 p.min_stock AS "Existencia mínima" 
FROM
 public.products AS p 
INNER JOIN
 public.categories AS c ON p.category_id = c.id 
WHERE
 p.active = TRUE AND
 c.active = TRUE AND
 p.sale_price > 0 AND
 p.stock > 0 
ORDER BY
 CONCAT(c.name, ' ', p.name);
-- Obtener configuración del emisor para ARCA: ambiente, CUIT, punto de venta, tipo de comprobante y estado activo.
SELECT
 id,
 environment,
 cuit,
 point_of_sale,
 invoice_type,
 active
FROM
 public.arca_configuration 
ORDER BY
 id;
-- Listado de ventas
SELECT
 s.customer_name AS "Nombre cliente",
 s.issue_date AS "Día de venta",
 s.status AS "Estado",
 s.arca_status AS "Estado ARCA",
 s.subtotal AS "Subtotal",
 s.vat_total AS "Total impuestos",
 s.total AS "Total",
 s.created_at AS "Generado el",
 s.change_amount AS "Cantidad vuelto",
 i.quantity AS "Cantidad",
 i.unit_price AS "Precio unitario",
 i.subtotal AS "Subtotal",
 i.description AS "Producto",
 i.net_amount AS "Cantidad neta",
 i.vat_amount AS "Cantidad impuestos",
 i.total AS "Total",
 p.payment_method AS "Método de pago",
 p.amount AS "Cantidad",
 p.received_amount AS "Cantidad recibida" 
FROM
 public.sales AS s 
INNER JOIN
 public.sale_items AS i ON i.sale_id = s.id 
INNER JOIN
 public.sale_payments AS p ON p.sale_id = s.id 
ORDER BY
 s.created_at ASC;
-- No hay registros en la tabla arca.configuration, por lo tanto no se pueden confirmar ventas en el POS
SELECT
 id,
 environment,
 cuit,
 point_of_sale,
 invoice_type,
 active
FROM
 public.arca_configuration 
WHERE
 active = TRUE 
ORDER BY
 point_of_sale ASC;
-- Insertar un registro de configuración de ARCA para poder confirmar ventas
INSERT INTO public.arca_configuration (environment, cuit, point_of_sale, invoice_type) VALUES ('HOMOLOGATION', '20216044208', 1, 1);
-- Insertar otro para Factura B
INSERT INTO public.arca_configuration (environment, cuit, point_of_sale, invoice_type) VALUES ('HOMOLOGATION', '20111111112', 1, 6);
-- Comprobar emisión de factura B
SELECT * FROM public.arca_configuration WHERE active = TRUE AND invoice_type = 6;
~~~
