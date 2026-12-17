# Apertura de Caja

¿Cómo es el procedimiento para abrir la caja una vez realizado el login exitoso?

Accedemos a la siguiente URL:

[![POS](pos.png "POS")](https://www.luislopez.com.ar/comercioLu/pos.html "POS")

Realizar los siguientes pasos:

## 1. Autenticación del cajero

El usuario ingresa su nombre de usuario y contraseña en el formulario de login.

El frontend envía:

~~~http
POST /api/auth/login
Content-Type: application/json
~~~

El backend valida las credenciales y, si son correctas:

* Devuelve los datos del usuario autenticado.
* Genera un token de sesión.
* Guarda el hash del token en la base de datos.
* Envía una cookie comercio_session al navegador.

La cookie permite identificar al usuario en las siguientes solicitudes.

## 2. Consultar el estado de la caja

Después del login, pos.js consulta:

~~~html
GET /api/cash-sessions/current
~~~

El backend verifica la cookie y obtiene el usuario autenticado. Luego consulta si existe una sesión de caja abierta.

La respuesta contiene dos elementos:

* authenticatedUser: información del cajero.
* session: información de la sesión de caja, o null si no hay ninguna abierta.

Hay dos situaciones posibles.

### A. No existe una sesión abierta

El frontend muestra el formulario para abrir la caja:

<section style="width: 100%; max-width: 780px; border: 1px solid #e2e8f0; border-radius: 12px; padding: 20px 24px; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f8fafc; color: #0f172a; box-sizing: border-box;">
  <h2 style="margin: 0 0 16px 0; font-size: 16px; font-weight: 700; color: #0f172a;">Apertura de caja</h2>
  <p style="margin: 0 0 18px 0; font-size: 14px; color: #334155;">Caja principal</p>
  <p style="margin: 0 0 16px 0; font-size: 14px; color: #334155;">Monto inicial de efectivo</p>
  <p style="margin: 0 0 16px 0; font-size: 24px; font-weight: 700; color: #0f172a; letter-spacing: -0.3px;">$ 0,00</p>
  <p style="margin: 0 0 14px 0; font-size: 13px; color: #475569;">Ejemplo: efectivo disponible en el cajón al comenzar la jornada.</p>
  <div style="margin-bottom: 18px;">
    <span style="display: inline-block; background-color: #faece3; color: #8c4a27; font-size: 13px; font-weight: 600; padding: 4px 12px; border-radius: 999px;">Caja cerrada</span>
  </div>
  <button type="button" style="width: 100%; background-color: #eceff2; color: #475569; border: none; border-radius: 999px; padding: 12px 20px; font-size: 15px; font-weight: 500; cursor: pointer; margin-bottom: 16px; font-family: inherit;">Abrir caja</button>
  <p style="margin: 0; font-size: 14px; color: #334155;">Representación del formulario; los controles reales pertenecen a pos.html.</p>
</section>

El cajero ingresa el monto inicial de efectivo. Por ejemplo, $50.000,00.

Al presionar Abrir caja, pos.js envía:

~~~http
POST /api/cash-sessions/open
Content-Type: application/json
~~~

Con este cuerpo:

~~~json
{
    "openingAmount": 50000.00
}
~~~

El backend realiza las siguientes operaciones:

1. Comprueba que el usuario esté autenticado.
2. Comprueba que la caja esté activa.
3. Verifica que no exista otra sesión abierta.
4. Registra una nueva fila en cash_sessions.
5. Asigna el usuario autenticado a opened_by.
6. Registra el monto inicial y la fecha de apertura.
7. Establece status = 'OPEN'.

Si la operación resulta exitosa, devuelve los datos de la sesión abierta.

### B. Ya existe una sesión abierta

El frontend no muestra el formulario de apertura. En su lugar, presenta:

* Nombre de la caja.
* Nombre del cajero que la abrió.
* Fecha y hora de apertura.
* Monto inicial.
* Formulario para cerrar la caja.

## 3. Habilitar el punto de venta

Cuando la apertura se confirma correctamente, pos.js actualiza la interfaz:

* Oculta el formulario de apertura.
* Muestra la información de la sesión.
* Habilita el punto de venta.
* Permite comenzar a cargar productos y registrar ventas.

<section style="width: 100%; max-width: 780px; border: 1px solid #e2e8f0; border-radius: 12px; padding: 18px 22px; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f8fafc; color: #0f172a; box-sizing: border-box;">
  <header style="display: flex; justify-content: space-between; align-items: center; padding-bottom: 14px; border-bottom: 1px solid #e2e8f0;">
    <strong style="font-size: 16px; font-weight: 700; color: #0f172a;">Caja principal</strong>
    <span style="background-color: #dcfce7; color: #15803d; font-size: 12px; font-weight: 600; padding: 4px 12px; border-radius: 999px;">Abierta</span>
  </header>
  <dl style="margin: 0; padding: 14px 0; border-bottom: 1px solid #e2e8f0; display: flex; flex-direction: column; gap: 14px; font-size: 15px;">
    <div style="display: flex; justify-content: space-between; align-items: center;">
      <dt style="margin: 0; color: #475569; font-weight: 400;">Cajero</dt>
      <dd style="margin: 0; color: #0f172a; font-weight: 700;">Usuario autenticado</dd>
    </div>
    <div style="display: flex; justify-content: space-between; align-items: center;">
      <dt style="margin: 0; color: #475569; font-weight: 400;">Monto inicial</dt>
      <dd style="margin: 0; color: #0f172a; font-weight: 700;">$50.000,00</dd>
    </div>
    <div style="display: flex; justify-content: space-between; align-items: center;">
      <dt style="margin: 0; color: #475569; font-weight: 400;">Estado</dt>
      <dd style="margin: 0; color: #0f172a; font-weight: 700;">OPEN</dd>
    </div>
  </dl>
  <footer style="display: flex; align-items: center; gap: 8px; padding-top: 14px;">
    <svg width="18" height="18" viewBox="0 0 24 24" fill="#15803d" style="flex-shrink: 0;">
      <circle cx="12" cy="12" r="10" />
      <path d="M8.5 12.5l2.5 2.5 5-5.5" fill="none" stroke="#ffffff" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" />
    </svg>
    <strong style="font-size: 15px; font-weight: 700; color: #0f172a;">Punto de venta habilitado</strong>
  </footer>
</section>

## 4. Resumen del flujo completo

~~~text
LOGIN EXITOSO
     |
     v
GET /api/cash-sessions/current
     |
     v
¿Existe una sesión abierta?
     |
     +------ NO ------+
     |                |
     v                |
Mostrar formulario    |
de apertura           |
     |                |
     v                |
Ingresar monto        |
inicial               |
     |                |
     v                |
POST /api/cash-sessions/open
     |                |
     v                |
Registrar sesión      |
en PostgreSQL         |
     |                |
     +----------------+
             |
             v
      CAJA ABIERTA
             |
             v
   Habilitar punto de venta
             |
             v
       Registrar ventas
~~~

Una consideración importante

La apertura de caja no debe depender únicamente de que el frontend muestre un formulario o habilite botones.

El backend debe verificar que exista una sesión abierta antes de confirmar cada venta. Además, debe obtener el cash_session_id y el user_id desde la sesión autenticada, nunca confiar en valores enviados por JavaScript.

De esta manera, no se pueden registrar ventas sin una caja abierta, aunque alguien intente invocar directamente los endpoints de la API.

El siguiente paso es implementar en pos.js la secuencia de login → consulta de caja → apertura → habilitación del punto de venta, conectándola con los formularios que ya agregamos a pos.html.
