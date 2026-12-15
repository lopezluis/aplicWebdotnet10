# Error HTTP 409

![Captura del error](errorHttp409_01.jpg "Captura del error")

## Explicación técnica

El error HTTP 409 (Conflict) al guardar un producto indica que el backend detectó un conflicto con los datos que intentás insertar.

En la aplicación Mercado María Luz, la causa más probable es que estés intentando guardar en la base de datos, un producto que tiene un valor duplicado en alguna columna que posee una restricción UNIQUE.

La tabla que almacena productos, tiene estas 2 restricciones:

| Columna | Restricción          | Motivo del conflicto                              |
|---------|----------------------|---------------------------------------------------|
| code    | products_code_key    | Ya existe otro producto con ese código.           |
| barcode | products_barcode_key | Ya existe otro producto con ese código de barras. |

PostgreSQL versión 17.12, identifica estas situaciones con el código 23505 (unique_violation).

## Explicación entendible

Estás volviendo a ingresar un valor en "Código" o "Código de barras" que ya lo tenés en uso en otro producto.

Ese otro producto, puede ser un producto que hayas "Eliminado", porque la eliminación de registros en base de datos, se hace en forma lógica, no física. El "por qué"" en el sistema "Mercado María Luz" tiene una explicación un poco engorrosa.

La eliminación lógica (o soft delete) suele preferirse porque en realidad es un UPDATE que marca el registro como inactivo o eliminado (por ejemplo, con deleted_at o active = false), en vez de borrar la fila con un DELETE. Así se conserva el historial, se evita romper referencias y se puede recuperar datos si se eliminaron equivocadaqmente.

Motivos de implementar la eliminación lógica:

* **Recuperación ante errores**: Si alguien borra algo por accidente, volvés atrás cambiando el estado sin depender de un backup.
* **Auditoría y trazabilidad**: Queda registro de qué existía, cuándo se dio de baja y qué pasó con el historial del sistema.
* **Integridad referencial**: Al no desaparecer la fila, las relaciones con otras tablas (como facturas, pedidos o registros vinculados) no fallan por claves foráneas ni pierden contexto histórico.
* **Reportes y métricas**: Podés analizar datos pasados o tendencias sin que desaparezcan registros que antes formaban parte del negocio.

La explicación tiene muchos más detalles, es parte de una materia que se estudia en la facultad.

Si vamos a ser muy rigurosos y específicos, la implementación de la aplicación "Mercado María Luz", le falta la parte que busca en base de datos entre el lapso que presionás el botón "Guardar", hasta que se ejecuta la inserción física del nuevo dato, la búsqueda de si alguna de esas 2 columnas existe un registro previo, con el mismo valor que intentás guardar ahora, si existe pueden darse 2 alternativas, que el registro con el valor duplicado, está lógicamente borrado o sea un registro real y correcto. en el primer caso debería preguntarle al usuario si desea recuperar el registro borrado o prefiere reemplazarlo por el que ingresó y desea almacenar, en el segundo caso, directamente tiene prioridad el registro que ya existe, respecto al que ingresó y desea almacenar, se debe indicar que la aplicación descarta el que desea almacenar.

Esta última implementación está en lista de espera, solo que hay otras implementaciónes que tienen mayor prioridad.
