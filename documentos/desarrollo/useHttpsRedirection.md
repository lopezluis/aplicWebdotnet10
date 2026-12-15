# Advertencia de dotnet UseHttpsRedirection

~~~text
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
~~~

## ¿A qué se debe. cómo se puede resolver?

La advertencia significa que ASP.NET Core está intentando redirigir las solicitudes HTTP a HTTPS, pero no puede determinar a qué puerto HTTPS debe hacerlo.

No es necesariamente un error que impida ejecutar la aplicación. Es una advertencia que suele aparecer cuando se utiliza app.UseHttpsRedirection() sin haber configurado un puerto HTTPS.

## 1. ¿Por qué aparece?

En "Mercado María Luz", ejecutás la aplicación mediante:

~~~bash
dotnet run --project backend/Comercio.Api --urls http://localhost:5080
~~~

Eso significa que Kestrel está escuchando por HTTP en el puerto 5080.

Si en Program.cs tenés:

~~~cs
app.UseHttpsRedirection();
~~~

ASP.NET Core intenta averiguar cuál es el puerto HTTPS al que debe redirigir las solicitudes, pero no lo encuentra configurado.

Además, en tu arquitectura, Apache funciona como proxy inverso y recibe las conexiones HTTPS del navegador, mientras que se comunica con Kestrel mediante HTTP en localhost:5080.

## 2. Solución recomendada para tu arquitectura

En tu caso, no necesitás que Kestrel redirija HTTP a HTTPS, porque esa responsabilidad ya corresponde a Apache.

Por lo tanto, si Apache recibe las conexiones HTTPS y las reenvía a:

~~~url
http://localhost:5080/
~~~

podés quitar de Program.cs esta instrucción:

~~~cs
app.UseHttpsRedirection();
~~~

Dejá la configuración de archivos estáticos y controladores:

~~~cs
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();
~~~

Con esto desaparece la advertencia y Kestrel continúa atendiendo las solicitudes HTTP internas.

## 3. ¿Qué pasa si quiero conservar UseHttpsRedirection()?

Hay alternativas, pero no son necesarias para tu arquitectura actual.

Por ejemplo, podrías configurar explícitamente el puerto HTTPS:

~~~cs
builder.Services.AddHttpsRedirection(options =>
{
    options.HttpsPort = 443;
});
~~~

Sin embargo, no te recomiendo hacerlo en este caso: Kestrel no escucha en el puerto 443; Apache es quien termina la conexión HTTPS. Configurar ese puerto podría provocar redirecciones innecesarias o incorrectas si el middleware recibe solicitudes HTTP internas.

## 4. Una consideración adicional: encabezados del proxy

Si en algún momento necesitás que ASP.NET Core conozca el protocolo original utilizado por el navegador, podés configurar los encabezados reenviados de Apache (X-Forwarded-Proto).

En ese caso, configurá UseForwardedHeaders() antes de cualquier middleware que necesite conocer el esquema original de la solicitud. Esto es especialmente importante si utilizás políticas como autenticación, generación de URL o redirecciones.

La documentación oficial de Microsoft explica este escenario: Aplicar HTTPS en ASP.NET Core.

Mi recomendación: para tu aplicación Comercio, mantené HTTPS en Apache y HTTP entre Apache y Kestrel (localhost:5080). Eliminá `app.UseHttpsRedirection()` de `Program.cs`. Es la solución más sencilla y coherente con el esquema de proxy inverso que estás implementando.
