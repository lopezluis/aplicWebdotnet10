# Eliminación de obligatoriedad del ingreso de "Código"

Dado que se realizó la modificación del agregado de VatRate y VatCategory al ABM de Producto, aprovechemos que el código correspondiente al campo public.products.code de base de datos, que aparece en el cuadro de texto con etiquete "Código *", deje de ser obligatorio para el usuario y se genere automáticamente a partir de un patrón de 3 letras seguidas de 3 números, en el caso que el usuario lo deje en blanco. Y quitar el * para que solo quede "Código".

Sí. Conviene que la generación del código se realice en el backend, no en JavaScript. De esa manera, el código se genera aunque el producto se cree mediante otra interfaz o una solicitud directa a la API.

El comportamiento será el siguiente:

* El campo Código deja de ser obligatorio.
* Si el usuario ingresa un código, se conserva y se comprueba su unicidad.
* Si lo deja vacío o contiene solamente espacios, el sistema genera uno automáticamente.
* El formato será exactamente AAA999: tres letras mayúsculas seguidas de tres dígitos. Por ejemplo, ABC123.
* La restricción UNIQUE de PostgreSQL se mantiene para impedir duplicados.

Hay que modificar el formulario, ProductWriteRequest, ProductService y el método CreateAsync de ProductRepository. No es necesario permitir valores nulos en public.products.code: la base de datos seguirá almacenando siempre un código.

## 1. ProductWriteRequest.cs

Actualmente, Code tiene el atributo [Required]. Hay que quitarlo y admitir que la propiedad llegue vacía:

~~~cs
[StringLength(40)]
public string? Code { get; set; }
~~~

No agregaría una validación de formato AAA999 a esta propiedad, porque el patrón se aplica únicamente a los códigos generados automáticamente. Si el usuario escribe un código manualmente, se conserva el comportamiento actual.

## 2. ProductService.cs

En el método MapRequest, reemplazá:

~~~cs
Code = request.Code.Trim(),
~~~

por:

~~~cs
Code = request.Code?.Trim() ?? string.Empty,
~~~

Así, si el usuario no ingresa un código, el servicio entrega una cadena vacía al repositorio.

## 3. ProductRepository.cs

La generación debe realizarse al insertar el producto. Además, hay que contemplar que dos operaciones simultáneas podrían generar el mismo código: PostgreSQL debe seguir controlando la unicidad y el repositorio debe intentar otro código si se produce una colisión de un código generado automáticamente.

Agregá este using:

~~~cs
using System.Security.Cryptography;
~~~

Incorporá este método privado en ProductRepository:

~~~cs
private static string GenerateProductCode()
{
    const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    var code = new char[6];

    for (int i = 0; i < 3; i++)
    {
        code[i] = letters[
            RandomNumberGenerator.GetInt32(letters.Length)
        ];
    }

    int number = RandomNumberGenerator.GetInt32(1000);

    code[3] = (char)('0' + number / 100);
    code[4] = (char)('0' + number / 10 % 10);
    code[5] = (char)('0' + number % 10);

    return new string(code);
}
~~~

Ejemplos de códigos generados:

~~~text
ABC123
KLM007
XYZ845
QWE092
~~~

Modificación de CreateAsync:

En el método actual, la inserción se realiza una sola vez. Hay que convertir esa operación en un ciclo de reintentos cuando el código se haya generado automáticamente.

La lógica debe ser:

1. Determinar si product.Code está vacío.
2. Si está vacío, generar un código.
3. Ejecutar el INSERT utilizando ese código.
4. Si PostgreSQL informa una violación de products_code_key y el código fue generado automáticamente, generar otro y repetir.
5. Si el código fue ingresado manualmente, conservar el tratamiento actual del conflicto.

Es importante que el reintento se limite a products_code_key: un conflicto en products_barcode_key debe seguir generando el error correspondiente.

No reemplazaría todo el SQL del INSERT que ya tenés, porque también hay que conservar las modificaciones recientes de vat_rate y vat_category. La modificación debe integrarse en el método actual.

## 4. Formulario HTML

El campo debe quedar así:

~~~html
<label for="code">Código</label>

<input
    type="text"
    id="code"
    name="code"
    maxlength="40"
>
~~~

Se elimina tanto el asterisco como el atributo required.

También hay que quitar cualquier validación JavaScript que impida guardar el formulario cuando code esté vacío.

## 5. ¿Qué sucede al modificar un producto?

Mi recomendación es que la generación automática se aplique solamente al crear productos. Al modificar uno existente, si el campo Código queda vacío, el sistema debería conservar el código anterior, en lugar de asignarle uno nuevo accidentalmente.

Resultado esperado

<div style="display: flex; flex-direction: column; gap: 16px;">
    <div style="display: flex; flex-direction: column; gap: 8px;">
        <strong>Nuevo producto</strong>
        <div style="display: flex; align-items: center; gap: 8px;">
            <div style="flex: 1; padding: 10px; border: 1px solid #ccc; border-radius: 6px;">
                <span style="color: #888;">Vacío</span>
            </div>
            <span style="color: #888;">→</span>
            <div style="flex: 1; padding: 10px; background-color: #f0f0f0; border-radius: 6px;">
                <strong>ABC123</strong>
            </div>
        </div>
        <span style="font-size: 12px; color: #888;">
            El sistema genera el código al guardar.
        </span>
    </div>
    <div style="border-top: 1px solid #ddd; padding-top: 16px; display: flex; flex-direction: column; gap: 8px;">
        <strong>Código ingresado manualmente</strong>
        <div style="display: flex; align-items: center; gap: 8px;">
            <div style="flex: 1; padding: 10px; border: 1px solid #ccc; border-radius: 6px;">
                <strong>LEC001</strong>
            </div>
            <span style="color: #888;">→</span>
            <div style="flex: 1; padding: 10px; background-color: #f0f0f0; border-radius: 6px;">
                <strong>LEC001</strong>
            </div>
        </div>
        <span style="font-size: 12px; color: #888;">
            Se conserva el código escrito por el usuario.
        </span>
    </div>
</div>

Una consideración: el espacio de códigos posibles es de 17.576.000 combinaciones. Es suficiente para comenzar, pero conviene mantener el control de unicidad y los reintentos.

Para integrar esto sin alterar el ABM que ya funciona, lo ideal es revisar las versiones actuales de ProductWriteRequest.cs, ProductService.cs, ProductRepository.cs y el fragmento HTML/JavaScript del formulario. En particular, necesito la versión actualizada del repositorio que ya incorpora los campos de IVA. Con esos archivos puedo devolverte las modificaciones exactas, respetando el código que ya tenés implementado.
