# Procedimiento para abrir una caja

No puedo abrir una caja, el endpoint "api/cash-sessions/open" me responde:

~~~json
{
  "status": 401,
  "title": "Unauthorized",
  "traceId": "00-ff4f049492affcff6ee8ad104bbbcb2c-a67809f3b93a117f-02",
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.2"
}
~~~

## ¿cómo es el procedimiento para abrir una caja?

El error 401 Unauthorized indica que el endpoint api/cash-sessions/open no está recibiendo una sesión de usuario autenticada válida.

No se puede abrir una caja directamente: primero hay que iniciar sesión con un usuario de public.users. Después, la API identifica automáticamente al cajero mediante la cookie comercio_session.

## 1. Procedimiento correcto

El orden de las operaciones es:

### A. Iniciar sesión

~~~http
POST /api/auth/login
~~~

Enviar el nombre de usuario y la contraseña.

### B. Verificar la autenticación

~~~http
GET /api/auth/me
~~~

Debe devolver los datos del usuario autenticado.

### C. Consultar la caja

~~~http
GET /api/cash-sessions/current
~~~

Si todavía no se abrió, debe devolver session: null.

### D. Abrir la caja

~~~http
POST /api/cash-sessions/open
~~~

Enviar el importe inicial.

## 2. Iniciar sesión

Primero enviá esta solicitud:

~~~http
POST /api/auth/login
Content-Type: application/json
~~~

Por ejemplo:

~~~json
{
    "username": "caja@luislopez.com.ar",
    "password": "¡Cobrador01!"
}
~~~

~~~bash
/usr/bin/curl -X POST -k -H "Content-Type: application/json" -d '{"username": "caja@luislopez.com.ar","password": "¡Cobrador01!"}' https://www.luislopez.com.ar/comercioLu/api/auth/login | /usr/bin/jp '@'
~~~

Responde:

~~~json
{
  "fullName": "Luis",
  "id": 1,
  "username": "caja@luislopez.com.ar"
}
~~~

Si las credenciales son correctas, el servidor responde con los datos del usuario y establece la cookie comercio_session.

La cookie es importante: contiene el token que permite identificar al usuario en las siguientes solicitudes.

## 3. Verificar que la autenticación funciona

A continuación, solicitá:

~~~http
GET /api/auth/me
~~~

Debe devolver algo similar a:

~~~json
{
    "id": 1,
    "username": "caja@luislopez.com.ar",
    "fullName": "Nombre del cajero"
}
~~~

Autenticación correcta Si recibís HTTP 200, el usuario está autenticado.

~~~bash
/usr/bin/curl -X GET -k https://www.luislopez.com.ar/comercioLu/api/auth/me | /usr/bin/jp '@'
~~~

Responde:

~~~json
{
  "status": 401,
  "title": "Unauthorized",
  "traceId": "00-2385ad8b91f44cafdc19b2caf221cb93-6f0414ba62235fa6-02",
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.2"
}
~~~

Si recibís HTTP 401, todavía existe un problema con la cookie o con la sesión almacenada en PostgreSQL. No continúes con la apertura hasta resolverlo.

## 4. Abrir la caja

Una vez autenticado el usuario:

~~~http
POST /api/cash-sessions/open
Content-Type: application/json
Cuerpo:
{
    "openingAmount": 50000.00
}
~~~

~~~bash
/usr/bin/curl -X POST -k -H "Content-Type: application/json" -d '{"openingAmount":50000.00}' https://www.luislopez.com.ar/comercioLu/api/cash-sessions/open | /usr/bin/jp '@'
~~~

La respuesta debe ser HTTP 201 Created y contener la sesión abierta.

Por ejemplo, conceptualmente:

~~~json
{
    "id": 1,
    "cashRegisterId": 1,
    "cashRegisterName": "Caja principal",
    "openedBy": 1,
    "openedByName": "Nombre del cajero",
    "openingAmount": 50000.00,
    "status": "OPEN"
}
~~~

La API obtiene openedBy de la sesión autenticada. No tenés que enviarlo en el JSON.

## 5. Revisar por qué estás recibiendo HTTP 401

En tu caso, hay tres comprobaciones importantes:

Cookie: verificá en las herramientas de desarrollador del navegador (F12 → Application → Cookies) que exista comercio_session para www.luislopez.com.ar.

Solicitud: en F12 → Network → api/cash-sessions/open → Request Headers, verificá que se envíe la cabecera Cookie con esa cookie.

Sesión PostgreSQL: comprobá que el token corresponda a una sesión no revocada y que el usuario siga activo. El endpoint /api/auth/me ya realiza esa comprobación.

Si utilizás fetch desde otro origen, las solicitudes deben incluir:

credentials: "include"

Y el servidor debe tener CORS configurado para admitir credenciales desde el origen concreto del frontend.

## 6. Hagamos primero una prueba

Antes de modificar el código de caja, quiero comprobar si el problema está en la autenticación o en el controlador.

¿Qué respuesta obtenés al ejecutar GET /api/auth/me inmediatamente después de iniciar sesión mediante POST /api/auth/login?

Ese resultado nos permitirá localizar el problema sin modificar innecesariamente CashSessionsController, CashSessionService ni CashSessionRepository.

# Implementación inicial del POS

¿Cuál es el contenido inicial de los archivos "backend/Comercio.Api/wwwroot/pos.html", "backend/Comercio.Api/wwwroot/css/pos.css" y "backend/Comercio.Api/wwwroot/js/pos.js"?

La propuesta respeta la estructura existente de Comercio: pos.html será la página de entrada, css/pos.css contendrá los estilos compartidos y js/pos.js gestionará la autenticación y la sesión del cajero.

El primer objetivo es que el login funcione correctamente con tus endpoints actuales (/api/auth/login, /api/auth/me y /api/auth/logout). La interfaz del POS quedará preparada para incorporar después el escaneo de productos y los pagos.

## 1. backend/Comercio.Api/wwwroot/pos.html

Este archivo contiene el formulario de autenticación y la estructura inicial del punto de venta.

~~~html
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">

    <meta name="description" content="Sistema de gestión comercial">

    <title>Mercado María Luz - Punto de venta</title>

    <link rel="stylesheet" href="css/pos.css">

    <script>
        window.COMERCIO_API_BASE =
            window.location.pathname.startsWith("/comercioLu/")
                ? `${window.location.origin}/comercioLu/api`
                : `${window.location.origin}/api`;
    </script>

    <script src="js/pos.js" defer></script>
</head>

<body>

    <header class="main-header">
        <div class="container">
            <h1>Mercado María Luz</h1>
            <span class="header-subtitle">Gestión comercial</span>
        </div>
    </header>

    <main class="container">

        <!-- Inicio de sesión -->

        <section id="loginPanel" class="auth-layout">

            <div class="auth-card">

                <h2>Iniciar sesión</h2>

                <p class="auth-description">
                    Ingresá tus credenciales para acceder al sistema.
                </p>

                <form id="loginForm">

                    <div class="form-field">
                        <label for="username">Usuario</label>

                        <input
                            type="text"
                            id="username"
                            name="username"
                            autocomplete="username"
                            maxlength="50"
                            required>
                    </div>

                    <div class="form-field">
                        <label for="password">Contraseña</label>

                        <input
                            type="password"
                            id="password"
                            name="password"
                            autocomplete="current-password"
                            required>
                    </div>

                    <div
                        id="loginMessage"
                        class="status-message"
                        role="alert"
                        aria-live="polite">
                    </div>

                    <button
                        type="submit"
                        id="loginButton"
                        class="primary-button">
                        Iniciar sesión
                    </button>

                </form>

            </div>

        </section>

        <!-- Punto de venta -->

        <section id="posPanel" hidden>

            <section class="page-heading">

                <div>
                    <h2>Punto de venta</h2>

                    <p>
                        Facturación y control de ventas.
                    </p>
                </div>

                <div class="user-information">

                    <span id="authenticatedUser"></span>

                    <button
                        type="button"
                        id="logoutButton"
                        class="secondary-button">
                        Cerrar sesión
                    </button>

                </div>

            </section>

            <!-- Estado de la caja -->

            <section class="products-panel">

                <h3>Estado de caja</h3>

                <div
                    id="cashSessionMessage"
                    class="status-message"
                    role="status"
                    aria-live="polite">
                </div>

                <div id="cashSessionInformation" hidden>

                    <p>
                        Caja:
                        <strong id="cashRegisterName"></strong>
                    </p>

                    <p>
                        Cajero:
                        <strong id="cashierName"></strong>
                    </p>

                    <p>
                        Apertura:
                        <strong id="cashSessionOpenedAt"></strong>
                    </p>

                    <p>
                        Importe inicial:
                        <strong id="cashOpeningAmount"></strong>
                    </p>

                </div>

            </section>

            <!-- Área inicial del POS -->

            <section
                id="posWorkspace"
                class="products-panel pos-workspace"
                hidden>

                <h3>Operaciones de venta</h3>

                <p>
                    La sesión de caja está abierta.
                </p>

                <p>
                    El punto de venta se implementará en esta sección.
                </p>

            </section>

        </section>

    </main>

    <footer class="main-footer">
        <div class="container">
            Sistema de gestión comercial
        </div>
    </footer>

</body>
</html>
~~~

## 2. backend/Comercio.Api/wwwroot/css/pos.css

Conservá todo su contenido y agregá al final el siguiente bloque:

~~~css
/* --------------------------------------------------
   Autenticación
-------------------------------------------------- */

.auth-layout
{
    display: flex;
    justify-content: center;
    align-items: flex-start;
    padding: 70px 15px;
}

.auth-card
{
    width: 100%;
    max-width: 420px;
    padding: 28px;
    background-color: white;
    border: 1px solid #dfe3e8;
    border-radius: 6px;
}

.auth-card h2
{
    margin: 0 0 10px;
    font-size: 23px;
}

.auth-description
{
    margin: 0 0 25px;
    color: #68737e;
    font-size: 14px;
}

.auth-card .form-field
{
    margin-bottom: 18px;
}

.auth-card .form-field label
{
    display: block;
    margin-bottom: 7px;
    font-size: 13px;
    font-weight: bold;
}

.auth-card .form-field input
{
    width: 100%;
    height: 42px;
    padding: 9px 10px;
    border: 1px solid #cbd1d8;
    border-radius: 4px;
    font-size: 14px;
}

.auth-card .form-field input:focus
{
    outline: 2px solid #9bbde0;
    border-color: #3879b9;
}

.primary-button
{
    width: 100%;
    min-height: 42px;
    border: 1px solid #263747;
    background-color: #263747;
    color: white;
    font-weight: bold;
}

.primary-button:hover:not(:disabled)
{
    background-color: #354d63;
}

/* --------------------------------------------------
   Visibilidad de paneles
-------------------------------------------------- */

#loginPanel[hidden],
#posPanel[hidden],
#cashSessionInformation[hidden],
#posWorkspace[hidden]
{
    display: none;
}

/* --------------------------------------------------
   Información del usuario
-------------------------------------------------- */

.user-information
{
    display: flex;
    align-items: center;
    gap: 12px;
    font-size: 13px;
}

.secondary-button
{
    background-color: #f5f7f9;
}

.pos-workspace
{
    margin-top: 22px;
}

/* --------------------------------------------------
   Pantallas pequeñas
-------------------------------------------------- */

@media (max-width: 650px)
{
    .auth-layout
    {
        padding: 35px 0;
    }

    .auth-card
    {
        padding: 20px;
    }

    .user-information
    {
        align-items: flex-start;
        flex-direction: column;
    }
}
~~~

## 3. backend/Comercio.Api/wwwroot/js/pos.js

Este JavaScript se encarga de:

Consultar si ya existe una sesión autenticada.

Mostrar el formulario de login cuando no existe.

Enviar las credenciales al backend.

Mantener la cookie mediante credentials: "include".

Consultar la sesión de caja.

Cerrar la sesión cuando el cajero lo solicita.

~~~js
"use strict";

// --------------------------------------------------
// Configuración
// --------------------------------------------------

const API_BASE_URL = window.COMERCIO_API_BASE;

// --------------------------------------------------
// Referencias HTML
// --------------------------------------------------

const loginPanel = document.getElementById("loginPanel");
const posPanel = document.getElementById("posPanel");

const loginForm = document.getElementById("loginForm");
const loginButton = document.getElementById("loginButton");
const loginMessage = document.getElementById("loginMessage");

const usernameInput = document.getElementById("username");
const passwordInput = document.getElementById("password");

const logoutButton = document.getElementById("logoutButton");

const authenticatedUser =
    document.getElementById("authenticatedUser");

const cashSessionMessage =
    document.getElementById("cashSessionMessage");

const cashSessionInformation =
    document.getElementById("cashSessionInformation");

const cashRegisterName =
    document.getElementById("cashRegisterName");

const cashierName =
    document.getElementById("cashierName");

const cashSessionOpenedAt =
    document.getElementById("cashSessionOpenedAt");

const cashOpeningAmount =
    document.getElementById("cashOpeningAmount");

const posWorkspace =
    document.getElementById("posWorkspace");

// --------------------------------------------------
// Formateadores
// --------------------------------------------------

const currencyFormatter = new Intl.NumberFormat("es-AR", {
    style: "currency",
    currency: "ARS"
});

const dateFormatter = new Intl.DateTimeFormat("es-AR", {
    dateStyle: "short",
    timeStyle: "short"
});

// --------------------------------------------------
// Mensajes
// --------------------------------------------------

function showMessage(element, message, type = "")
{
    element.textContent = message;
    element.className = "status-message";

    if (type) {
        element.classList.add(type);
    }
}

// --------------------------------------------------
// Errores de la API
// --------------------------------------------------

async function getApiError(response)
{
    try {

        const data = await response.json();

        if (data.errors) {

            const validationErrors = Object.values(data.errors)
                .flat()
                .join(" ");

            if (validationErrors) {
                return validationErrors;
            }
        }

        return data.detail ||
               data.title ||
               `Error HTTP ${response.status}`;

    } catch {

        return `Error HTTP ${response.status}`;
    }
}

// --------------------------------------------------
// Mostrar pantallas
// --------------------------------------------------

function showLogin(message = "", type = "")
{
    posPanel.hidden = true;
    loginPanel.hidden = false;

    showMessage(loginMessage, message, type);

    usernameInput.focus();
}

function showPOS(user)
{
    loginPanel.hidden = true;
    posPanel.hidden = false;

    authenticatedUser.textContent =
        `Cajero: ${user.fullName}`;

    cashierName.textContent = user.fullName;
}

// --------------------------------------------------
// Consultar usuario autenticado
// --------------------------------------------------

async function getAuthenticatedUser()
{
    const response = await fetch(
        `${API_BASE_URL}/auth/me`,
        {
            method: "GET",
            credentials: "include",
            headers: {
                "Accept": "application/json"
            }
        }
    );

    if (response.status === 401) {
        return null;
    }

    if (!response.ok) {
        throw new Error(await getApiError(response));
    }

    return await response.json();
}

// --------------------------------------------------
// Iniciar sesión
// --------------------------------------------------

async function login(event)
{
    event.preventDefault();

    if (!loginForm.reportValidity()) {
        return;
    }

    loginButton.disabled = true;

    showMessage(loginMessage, "Verificando credenciales...");

    const data = {
        username: usernameInput.value.trim(),
        password: passwordInput.value
    };

    try {

        const response = await fetch(
            `${API_BASE_URL}/auth/login`,
            {
                method: "POST",
                credentials: "include",
                headers: {
                    "Content-Type": "application/json",
                    "Accept": "application/json"
                },
                body: JSON.stringify(data)
            }
        );

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        // El backend establece la cookie HttpOnly.
        // Verificamos que el navegador pueda utilizarla.

        const user = await getAuthenticatedUser();

        if (!user) {
            throw new Error(
                "El inicio de sesión fue aceptado, pero no se pudo verificar la sesión."
            );
        }

        loginForm.reset();

        showPOS(user);

        await loadCashSession();

    } catch (error) {

        console.error("Error de autenticación:", error);

        showLogin(
            error.message,
            "error"
        );

    } finally {

        loginButton.disabled = false;
    }
}

// --------------------------------------------------
// Consultar sesión de caja
// --------------------------------------------------

async function loadCashSession()
{
    cashSessionInformation.hidden = true;
    posWorkspace.hidden = true;

    showMessage(
        cashSessionMessage,
        "Consultando estado de caja..."
    );

    try {

        const response = await fetch(
            `${API_BASE_URL}/cash-sessions/current`,
            {
                method: "GET",
                credentials: "include",
                headers: {
                    "Accept": "application/json"
                }
            }
        );

        if (response.status === 401) {

            showLogin(
                "La sesión de usuario ya no es válida.",
                "error"
            );

            return;
        }

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        const result = await response.json();

        const session = result.session;

        if (!session) {

            showMessage(
                cashSessionMessage,
                "No hay una sesión de caja abierta. Debés abrir la caja antes de realizar ventas.",
                "error"
            );

            return;
        }

        cashRegisterName.textContent =
            session.cashRegisterName;

        cashierName.textContent =
            session.openedByName;

        cashSessionOpenedAt.textContent =
            dateFormatter.format(new Date(session.openedAt));

        cashOpeningAmount.textContent =
            currencyFormatter.format(session.openingAmount);

        cashSessionInformation.hidden = false;
        posWorkspace.hidden = false;

        showMessage(
            cashSessionMessage,
            "La caja tiene una sesión abierta.",
            "success"
        );

    } catch (error) {

        console.error("Error al consultar la caja:", error);

        showMessage(
            cashSessionMessage,
            `No fue posible consultar la caja: ${error.message}`,
            "error"
        );
    }
}

// --------------------------------------------------
// Cerrar sesión
// --------------------------------------------------

async function logout()
{
    logoutButton.disabled = true;

    try {

        const response = await fetch(
            `${API_BASE_URL}/auth/logout`,
            {
                method: "POST",
                credentials: "include",
                headers: {
                    "Accept": "application/json"
                }
            }
        );

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        showLogin("Sesión cerrada correctamente.", "success");

    } catch (error) {

        console.error("Error al cerrar sesión:", error);

        showMessage(
            cashSessionMessage,
            `No fue posible cerrar la sesión: ${error.message}`,
            "error"
        );

    } finally {

        logoutButton.disabled = false;
    }
}

// --------------------------------------------------
// Eventos
// --------------------------------------------------

loginForm.addEventListener("submit", login);

logoutButton.addEventListener("click", logout);

// --------------------------------------------------
// Inicialización
// --------------------------------------------------

async function initialize()
{
    try {

        const user = await getAuthenticatedUser();

        if (!user) {

            showLogin();

            return;
        }

        showPOS(user);

        await loadCashSession();

    } catch (error) {

        console.error("Error al inicializar el POS:", error);

        showLogin(
            `No fue posible verificar la autenticación: ${error.message}`,
            "error"
        );
    }
}

initialize();
~~~

### 4. Cómo queda organizado el proyecto

<div style="border: 1px solid #d1d5db; border-radius: 8px; padding: 12px; margin-bottom: 12px;">
    <div style="display: flex; align-items: center; gap: 8px; margin-bottom: 12px;">
        <strong>backend/Comercio.Api/wwwroot/</strong>
    </div>
    <div style="padding-left: 24px;">
        <div style="display: flex; align-items: center; gap: 8px; margin-bottom: 8px;">
            <code>pos.html</code>
            <span style="background-color: #dcfce7; color: #166534; padding: 2px 8px; border-radius: 12px; font-size: 12px;">Nuevo</span>
        </div>
        <div style="margin-bottom: 8px;">
            <strong>css/</strong>
            <div style="padding-left: 24px; margin-top: 8px;">
                <div style="display: flex; align-items: center; gap: 8px;">
                    <code>pos.css</code>
                    <span style="background-color: #dbeafe; color: #1e40af; padding: 2px 8px; border-radius: 12px; font-size: 12px;">
                        Agregar estilos
                    </span>
                </div>
            </div>
        </div>
        <div>
            <strong>js/</strong>
            <div style="padding-left: 24px; margin-top: 8px;">
                <div style="display: flex; align-items: center; gap: 8px;">
                    <code>pos.js</code>
                    <span style="background-color: #dcfce7; color: #166534; padding: 2px 8px; border-radius: 12px; font-size: 12px;">
                        Nuevo
                    </span>
                </div>
            </div>
        </div>
    </div>
</div>

## 5. Dos consideraciones importantes antes de probarlo

Persistencia de la cookie

Actualmente, si AuthController no establece MaxAge o Expires, la cookie es de sesión del navegador. Como decidiste que el cajero permanezca autenticado incluso después de cerrar el navegador, en el método Login debemos agregar:

MaxAge = TimeSpan.FromDays(3650),

Además, al utilizar Apache como proxy HTTPS hacia Kestrel, hay que comprobar que Request.IsHttps se interprete correctamente para que la cookie se emita con Secure = true en producción.

Sesión de caja

Este código consulta si hay una caja abierta, pero todavía no permite abrirla ni cerrarla desde la interfaz. Esa será la siguiente funcionalidad que incorporaremos.

La primera prueba será abrir https://www.luislopez.com.ar/comercioLu/pos.html, ingresar con el usuario y contraseña existentes y verificar que el navegador envíe automáticamente la cookie a /api/auth/me.

Con esto tendremos la base del acceso al POS, sin alterar el ABM de Productos que ya funciona correctamente.
