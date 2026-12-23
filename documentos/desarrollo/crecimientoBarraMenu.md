# Crecimiento barra de menu

La barra de menú ahora es así:

~~~html
    <header class="main-header">
        <div class="container">
            <h1>Mercado María Luz</h1>
            <span class="header-subtitle">Gestión comercial</span>
        </div>
    </header>
~~~

Me gustaría que creciera, con el agregado de un menú hamburguesa a la izquierda, que permite cambiar de módulo en la aplicación, y in ícono a la derecha que muestre la sessión. En principio quisiera que sea una pieza de software independiente y autocontenida, que en el frontend, se pueda desplegar con apenas una línea de código.

En lugar de ampliar directamente el <header> de cada página, podemos crear un componente de navegación independiente, reutilizable en todos los módulos de Mercado María Luz.

La idea es implementarlo como un Web Component de JavaScript, utilizando la tecnología nativa de los navegadores.

## 1. Diseño propuesto

<section style="width: 100%; max-width: 780px; border: 1px solid #e2e8f0; border-radius: 12px; overflow: hidden; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f8fafc; color: #0f172a; box-sizing: border-box;">
  <header style="display: flex; justify-content: space-between; align-items: center; background-color: #1e2731; color: #ffffff; padding: 14px 20px;">
    <div style="display: flex; align-items: center; gap: 16px;">
      <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="#ffffff" stroke-width="2" stroke-linecap="round" style="flex-shrink: 0;">
        <line x1="4" y1="9" x2="20" y2="9" />
        <line x1="4" y1="15" x2="20" y2="15" />
      </svg>
      <div>
        <strong style="display: block; font-size: 16px; font-weight: 700; line-height: 1.25;">Mercado María Luz</strong>
        <span style="display: block; font-size: 13px; color: #cbd5e1; margin-top: 2px;">Gestión comercial</span>
      </div>
    </div>
    <svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="#ffffff" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink: 0;">
      <circle cx="12" cy="12" r="9" />
      <circle cx="12" cy="10" r="3" />
      <path d="M6.8 18.2a6 6 0 0 1 10.4 0" />
    </svg>
  </header>
  <div style="padding: 18px 22px; border-bottom: 1px solid #e2e8f0;">
    <h2 style="margin: 0 0 14px 0; font-size: 15px; font-weight: 700; color: #0f172a;">Menú hamburguesa</h2>
    <ul style="list-style: none; margin: 0; padding: 0; display: flex; flex-direction: column; gap: 14px; font-size: 15px; color: #0f172a;">
      <li style="display: flex; align-items: center; gap: 10px;">
        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#0f172a" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink: 0;">
          <rect x="3" y="3" width="7" height="7" rx="1" />
          <rect x="14" y="3" width="7" height="7" rx="1" />
          <rect x="14" y="14" width="7" height="7" rx="1" />
          <rect x="3" y="14" width="7" height="7" rx="1" />
        </svg>
        <span>Panel principal</span>
      </li>
      <li style="display: flex; align-items: center; gap: 10px;">
        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#0f172a" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink: 0;">
          <path d="M21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16z" />
          <polyline points="3.27 6.96 12 12.01 20.73 6.96" />
          <line x1="12" y1="22.08" x2="12" y2="12" />
        </svg>
        <span>Productos</span>
      </li>
      <li style="display: flex; align-items: center; gap: 10px;">
        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#0f172a" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink: 0;">
          <circle cx="9" cy="20" r="1.5" />
          <circle cx="18" cy="20" r="1.5" />
          <path d="M2 3h3l2.2 11.2a2 2 0 0 0 2 1.6h8.8a2 2 0 0 0 2-1.5L21 7H6" />
        </svg>
        <span>Punto de venta</span>
      </li>
    </ul>
  </div>
  <div style="padding: 18px 22px;">
    <h2 style="margin: 0 0 14px 0; font-size: 15px; font-weight: 700; color: #0f172a;">Icono de sesión</h2>
    <div style="display: flex; align-items: center; gap: 10px; margin-bottom: 12px; font-size: 15px; color: #0f172a;">
      <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#0f172a" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink: 0;">
        <circle cx="12" cy="12" r="9" />
        <circle cx="12" cy="10" r="3" />
        <path d="M6.8 18.2a6 6 0 0 1 10.4 0" />
      </svg>
      <span>Usuario autenticado</span>
    </div>
    <p style="margin: 0; font-size: 13px; color: #475569;">Identificación del usuario y opción para cerrar sesión.</p>
  </div>
</section>

El menú de la izquierda permitiría cambiar entre los módulos. El icono de la derecha mostraría el estado de autenticación y, al pulsarlo, desplegaría la información del usuario y las acciones de sesión.

## 2. Arquitectura independiente

Creamos un directorio específico:

~~~text
wwwroot/
│
├── components/
│   └── comercio-header/
│       └── comercio-header.js
│
├── css/
│   └── site.css
│
├── js/
│   └── products.js
│
├── index.html
└── pos.html
~~~

El componente tendría estas características:

* **Autocontenido**: HTML, CSS y JavaScript encapsulados en un único archivo.
* **Aislado**: utilizaría Shadow DOM para evitar conflictos con los estilos de los módulos.
* **Reutilizable**: el mismo componente se incorporaría en Productos, Punto de venta y futuros módulos.
* **Adaptable**: diseño para escritorio, tabletas y dispositivos móviles.
* **Autenticación compartida**: consultaría /api/auth/me y utilizaría la cookie comercio_session existente.
* **Navegación centralizada**: las direcciones de los módulos se definirían en un único lugar.

## 3. Incorporación con una sola línea

En cada página bastaría con incorporar:

~~~html
<script type="module" src="components/comercio-header/comercio-header.js"></script>
~~~

El componente se encargaría de insertar automáticamente la barra de navegación en la página. No sería necesario repetir su HTML ni su CSS en cada módulo.

## 4. Separación de responsabilidades

Es importante que el componente no se convierta en parte de la lógica del ABM o del POS.

| Componente         | Responsabilidad                   |
|--------------------|-----------------------------------|
| comercio-header.js | Navegación, presentación y sesión |
| products.js        | Operaciones del ABM               |
| pos.js             | Operaciones del punto de venta    |
| AuthController.cs  | Autenticación del usuario         |
| AuthService.cs     | Validación de credenciales        |

De esta manera, podremos modificar el aspecto de la barra, agregar módulos o cambiar la navegación sin tener que modificar el funcionamiento del ABM ni del POS.

Mi recomendación: construir primero comercio-header.js como componente independiente, probarlo en index.html y después incorporarlo a pos.html. Así podremos verificar que funciona correctamente antes de extenderlo al resto de la aplicación.

# Correción menú inicio sessión

En Productos, debería aparecer debajo del menú un mensaje similar a "Inicie sesión para operar", en el menu de inicio de sesión, es correcto en mensaje "Usuario no autenticado\nNo hay una sesión activa", en el lugar donde ahora se ve el logoutButton de Cerrar sesión, debería verse loginButton de Iniciar sesión, logoutButton de Cerrar sesión, debe verse cuando el usuario tenga sesión correctamente iniciada, ¿cómo corregimos?

Debemos diferenciar claramente los dos estados de autenticación:

Sin sesión: mostrar Iniciar sesión y el mensaje Inicie sesión para operar debajo de la barra, en el módulo Productos.

Con sesión: mostrar el nombre del usuario y Cerrar sesión; ocultar el mensaje de acceso.

La corrección se realiza dentro de comercio-header.js, sin modificar products.js.

## 1. Modificar el HTML del componente

Dentro de render(), reemplazá el bloque actual del panel de sesión por:

~~~html
<div id="sessionPanel" class="session-panel" hidden>

    <p id="sessionName">
        Consultando sesión...
    </p>

    <p id="sessionStatus" class="session-status"></p>

    <button id="loginButton" class="login" hidden>
        Iniciar sesión
    </button>

    <button id="logoutButton" class="logout" hidden>
        Cerrar sesión
    </button>

</div>
~~~

Debajo del cierre de \</header>, pero dentro del shadowRoot.innerHTML, agregá:

~~~html
<div id="accessMessage" class="access-message" hidden>
    Inicie sesión para operar.
</div>
~~~

## 2. Agregar los estilos

Dentro de \<style> incorporá:

~~~css
.login {
    display: block;
    width: 100%;
    color: #1d4ed8;
    font-size: 14px;
    text-align: left;
    padding: 10px;
}

.access-message {
    background: #fff3cd;
    color: #664d03;
    border-bottom: 1px solid #ffecb5;
    padding: 12px 20px;
    font-size: 14px;
}

.access-message[hidden] {
    display: none;
}
~~~

## 3. Obtener la referencia al nuevo botón

En render(), junto con las referencias existentes, agregá:

~~~js
this.loginButton =
    this.shadowRoot.getElementById("loginButton");

this.accessMessage =
    this.shadowRoot.getElementById("accessMessage");
~~~

## 4. Corregir checkSession()

Reemplazá la función completa por:

~~~js
async checkSession() {

    try {

        const response = await fetch(
            `${this.apiBase}/auth/me`,
            {
                method: "GET",
                credentials: "include"
            }
        );

        if (!response.ok) {
            throw new Error("Usuario no autenticado");
        }

        const user = await response.json();

        this.sessionName.textContent =
            user.fullName || user.username;

        this.sessionStatus.textContent =
            "Sesión iniciada";

        this.sessionIcon.textContent = "🟢";

        this.loginButton.hidden = true;
        this.logoutButton.hidden = false;
        this.accessMessage.hidden = true;

    }
    catch {

        this.sessionName.textContent =
            "Usuario no autenticado";

        this.sessionStatus.textContent =
            "No hay una sesión activa";

        this.sessionIcon.textContent = "⚪";

        this.loginButton.hidden = false;
        this.logoutButton.hidden = true;

        // El aviso se muestra únicamente en Productos.
        const path = window.location.pathname;

        const isProductsPage =
            path.endsWith("/") ||
            path.endsWith("/index.html");

        this.accessMessage.hidden = !isProductsPage;
    }
}
~~~

## 5. Una cuestión antes de implementar el botón de login

Para que Iniciar sesión abra un diálogo funcional y autentique correctamente, necesitamos respetar exactamente el formato que ya utiliza tu AuthController.

# Completar login

Con LoginRequest confirmado, utilizaremos exactamente Username y Password en el JSON enviado al backend. No necesitamos modificar AuthController, LoginRequest ni AuthService.

Vamos a incorporar el formulario de acceso dentro del propio comercio-header.js, manteniendo el aislamiento del componente.

## 1. Agregar el diálogo al HTML

Dentro de render(), inmediatamente después de accessMessage, agregá:

~~~html
<dialog id="loginDialog" class="login-dialog">

    <form id="loginForm">

        <h2>Iniciar sesión</h2>

        <label for="username">Usuario</label>
        <input
            id="username"
            name="username"
            type="text"
            maxlength="50"
            autocomplete="username"
            required>

        <label for="password">Contraseña</label>
        <input
            id="password"
            name="password"
            type="password"
            maxlength="200"
            autocomplete="current-password"
            required>

        <p id="loginMessage" class="login-message"></p>

        <div class="login-actions">

            <button type="button" id="cancelLoginButton">
                Cancelar
            </button>

            <button type="submit" id="submitLoginButton">
                Ingresar
            </button>

        </div>

    </form>

</dialog>
~~~

## 2. Agregar los estilos CSS

Dentro del \<style> del componente:

~~~css
.login-dialog {
    width: min(380px, calc(100% - 32px));
    border: 0;
    border-radius: 8px;
    padding: 24px;
    box-shadow: 0 8px 30px #0004;
}

.login-dialog::backdrop {
    background: #0008;
}

.login-dialog h2 {
    margin: 0 0 20px;
    font-size: 20px;
}

.login-dialog label {
    display: block;
    margin: 12px 0 5px;
    font-size: 14px;
}

.login-dialog input {
    width: 100%;
    padding: 10px;
    border: 1px solid #cbd5e1;
    border-radius: 4px;
    font-size: 15px;
}

.login-actions {
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    margin-top: 20px;
}

.login-actions button {
    font-size: 14px;
    padding: 8px 12px;
    border-radius: 4px;
    color: #202b38;
    background: #e2e8f0;
}

.login-actions button[type="submit"] {
    background: #1d4ed8;
    color: white;
}

.login-message {
    color: #b91c1c;
    font-size: 13px;
    min-height: 16px;
}
~~~

## 3. Obtener las referencias a los elementos

Dentro de render(), donde ya obtenés las referencias de los botones y paneles, agregá:

~~~js
this.loginDialog =
    this.shadowRoot.getElementById("loginDialog");

this.loginForm =
    this.shadowRoot.getElementById("loginForm");

this.loginMessage =
    this.shadowRoot.getElementById("loginMessage");

this.cancelLoginButton =
    this.shadowRoot.getElementById("cancelLoginButton");

this.submitLoginButton =
    this.shadowRoot.getElementById("submitLoginButton");
~~~

## 4. Incorporar los eventos

También dentro de render(), después de los eventos existentes:

~~~js
this.loginButton.addEventListener("click", () => {

    this.sessionPanel.hidden = true;

    this.loginMessage.textContent = "";

    this.loginForm.reset();

    this.loginDialog.showModal();

    this.shadowRoot.getElementById("username").focus();
});

this.cancelLoginButton.addEventListener("click", () => {
    this.loginDialog.close();
});

this.loginForm.addEventListener("submit", event => {
    event.preventDefault();
    this.login();
});
~~~

## 5. Incorporar la función login()

Agregala dentro de la clase ComercioHeader, después de checkSession():

~~~js
async login() {

    const username =
        this.shadowRoot.getElementById("username").value.trim();

    const password =
        this.shadowRoot.getElementById("password").value;

    this.loginMessage.textContent = "";

    this.submitLoginButton.disabled = true;

    try {

        const response = await fetch(
            `${this.apiBase}/auth/login`,
            {
                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                credentials: "include",

                body: JSON.stringify({
                    username: username,
                    password: password
                })
            }
        );

        const user = await response.json();

        if (!response.ok) {

            throw new Error(
                user.message ||
                "No fue posible iniciar sesión."
            );
        }

        this.sessionName.textContent =
            user.fullName || user.username;

        this.sessionStatus.textContent =
            "Sesión iniciada";

        this.sessionIcon.textContent = "🟢";

        this.loginButton.hidden = true;
        this.logoutButton.hidden = false;
        this.accessMessage.hidden = true;

        this.loginDialog.close();

    }
    catch (error) {

        this.loginMessage.textContent =
            error.message;

    }
    finally {

        this.submitLoginButton.disabled = false;

    }
}
~~~

## 6. Resultado esperado

<section style="width: 100%; max-width: 780px; border: 1px solid #e2e8f0; border-radius: 12px; padding: 20px 22px; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f8fafc; color: #0f172a; box-sizing: border-box;">
  <div style="padding-bottom: 22px; border-bottom: 1px solid #e2e8f0;">
    <h2 style="margin: 0 0 14px 0; font-size: 16px; font-weight: 700; color: #0f172a;">Sin sesión iniciada</h2>
    <header style="display: flex; justify-content: space-between; align-items: center; background-color: #1e2731; color: #ffffff; padding: 14px 20px; border-radius: 10px; margin-bottom: 14px;">
      <div style="display: flex; align-items: center; gap: 16px;">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="#ffffff" stroke-width="2" stroke-linecap="round" style="flex-shrink: 0;">
          <line x1="4" y1="9" x2="20" y2="9" />
          <line x1="4" y1="15" x2="20" y2="15" />
        </svg>
        <div>
          <strong style="display: block; font-size: 16px; font-weight: 700; line-height: 1.25;">Mercado María Luz</strong>
          <span style="display: block; font-size: 13px; color: #cbd5e1; margin-top: 2px;">Gestión comercial</span>
        </div>
      </div>
      <svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="#ffffff" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink: 0;">
        <circle cx="12" cy="12" r="9" />
        <circle cx="12" cy="10" r="3" />
        <path d="M6.8 18.2a6 6 0 0 1 10.4 0" />
      </svg>
    </header>
    <div style="background-color: #fef3c7; color: #78350f; font-size: 15px; padding: 14px 18px; border-radius: 8px; margin-bottom: 16px;">
      Inicie sesión para operar.
    </div>
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px;">
      <strong style="font-size: 16px; font-weight: 500; color: #0f172a;">Usuario no autenticado</strong>
      <span style="background-color: #eceff2; color: #334155; font-size: 13px; font-weight: 600; padding: 4px 12px; border-radius: 999px;">Sin sesión</span>
    </div>
    <p style="margin: 0; font-size: 14px; color: #475569;">Al abrir el panel de sesión aparece el botón Iniciar sesión.</p>
  </div>
  <div style="padding-top: 22px;">
    <h2 style="margin: 0 0 14px 0; font-size: 16px; font-weight: 700; color: #0f172a;">Con sesión iniciada</h2>
    <header style="display: flex; justify-content: space-between; align-items: center; background-color: #1e2731; color: #ffffff; padding: 14px 20px; border-radius: 10px; margin-bottom: 16px;">
      <div style="display: flex; align-items: center; gap: 16px;">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="#ffffff" stroke-width="2" stroke-linecap="round" style="flex-shrink: 0;">
          <line x1="4" y1="9" x2="20" y2="9" />
          <line x1="4" y1="15" x2="20" y2="15" />
        </svg>
        <div>
          <strong style="display: block; font-size: 16px; font-weight: 700; line-height: 1.25;">Mercado María Luz</strong>
          <span style="display: block; font-size: 13px; color: #cbd5e1; margin-top: 2px;">Gestión comercial</span>
        </div>
      </div>
      <svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="#ffffff" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" style="flex-shrink: 0;">
        <circle cx="12" cy="12" r="9" />
        <circle cx="12" cy="10" r="3" />
        <path d="M6.8 18.2a6 6 0 0 1 10.4 0" />
      </svg>
    </header>
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px;">
      <strong style="font-size: 16px; font-weight: 500; color: #0f172a;">Usuario autenticado</strong>
      <span style="background-color: #dcfce7; color: #15803d; font-size: 13px; font-weight: 600; padding: 4px 12px; border-radius: 999px;">Sesión iniciada</span>
    </div>
    <p style="margin: 0; font-size: 14px; color: #475569;">El panel muestra el nombre del usuario y Cerrar sesión. El aviso de acceso desaparece.</p>
  </div>
</section>

Importante: el diálogo autentica al usuario, pero todavía debemos proteger ProductsController.cs para que las operaciones del ABM no puedan ejecutarse sin una sesión válida. Ocultar la interfaz no constituye una protección del backend.

Una vez incorporados estos cambios, probemos primero el inicio de sesión correcto, las credenciales incorrectas y la persistencia de la sesión al recargar la página.
