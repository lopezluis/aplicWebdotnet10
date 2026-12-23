"use strict";

class ComercioHeader extends HTMLElement {

    constructor() {
        super();

        this.attachShadow({ mode: "open" });

        this.apiBase = window.COMERCIO_API_BASE || "https://www.luislopez.com.ar/comercioLu/api";

        this.modules = [
            {
                name: "Productos",
                url: "https://www.luislopez.com.ar/comercioLu/index.html",
                icon: "📦"
            },
            {
                name: "Punto de venta",
                url: "https://www.luislopez.com.ar/comercioLu/pos.html",
                icon: "🛒"
            }
        ];
    }

    connectedCallback() {
        this.render();
        this.checkSession();
    }

    render() {

        this.shadowRoot.innerHTML = `
        <style>
        :host {
            display: block;
            font-family: Arial, sans-serif;
        }

        * {
            box-sizing: border-box;
        }

        header {
            background: #202b38;
            color: white;
            padding: 12px 20px;
            display: flex;
            align-items: center;
            gap: 16px;
            position: relative;
        }

        button {
            border: 0;
            cursor: pointer;
            color: inherit;
            background: transparent;
            font-size: 22px;
            padding: 6px;
        }

        .brand {
            flex: 1;
        }

        .brand h1 {
            font-size: 21px;
            margin: 0;
        }

        .subtitle {
            display: block;
            color: #cbd5e1;
            font-size: 13px;
            margin-top: 3px;
        }

        .menu,
        .session-panel {
            position: absolute;
            top: 100%;
            background: white;
            color: #202b38;
            border: 1px solid #ddd;
            border-radius: 6px;
            box-shadow: 0 4px 12px #0002;
            z-index: 1000;
            min-width: 210px;
            padding: 8px;
        }

        .menu {
            left: 10px;
        }

        .session-panel {
            right: 10px;
        }

        .menu[hidden],
        .session-panel[hidden] {
            display: none;
        }

        .menu a {
            display: block;
            text-decoration: none;
            color: #202b38;
            padding: 10px;
            border-radius: 4px;
        }

        .menu a:hover {
            background: #edf2f7;
        }

        .session-panel p {
            margin: 8px;
            font-size: 14px;
        }

        .logout {
            display: block;
            width: 100%;
            color: #b91c1c;
            font-size: 14px;
            text-align: left;
            padding: 10px;
        }

        .session-status {
            color: #64748b;
            font-size: 12px;
        }

        @media (max-width: 480px) {
            header {
                padding: 10px;
                gap: 8px;
            }

            .brand h1 {
                font-size: 17px;
            }

            .subtitle {
                font-size: 11px;
            }
        }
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

        .session-icon {
            width: 36px;
            height: 36px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 50%;
            background: #16a34a;
        }

        .session-icon.inactive {
            background: #64748b;
        }

        .session-icon svg {
            width: 26px;
            height: 26px;
            flex-shrink: 0;
        }
        </style>

        <header>

        <button
        id="menuButton"
        aria-label="Abrir menú"
        aria-expanded="false">
        ☰
        </button>

        <div class="brand">
        <h1>Mercado María Luz</h1>
        <span class="subtitle">
        Gestión comercial
        </span>
        </div>

        <button
        id="sessionButton"
        aria-label="Información de sesión"
        aria-expanded="false">
        <span id="sessionIcon"></span>
        </button>

        <nav id="menu" class="menu" hidden>
        ${this.modules.map(module => `
            <a href="${module.url}">
            ${module.icon} ${module.name}
            </a>
            `).join("")}
            </nav>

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

            </header>

            <div id="accessMessage" class="access-message" hidden>
            Inicie sesión para operar.
            </div>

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
        `;

        this.menuButton =
        this.shadowRoot.getElementById("menuButton");

        this.sessionButton =
        this.shadowRoot.getElementById("sessionButton");

        this.menu =
        this.shadowRoot.getElementById("menu");

        this.sessionPanel =
        this.shadowRoot.getElementById("sessionPanel");

        this.sessionName =
        this.shadowRoot.getElementById("sessionName");

        this.sessionStatus =
        this.shadowRoot.getElementById("sessionStatus");

        this.sessionIcon =
        this.shadowRoot.getElementById("sessionIcon");

        this.logoutButton =
        this.shadowRoot.getElementById("logoutButton");

        this.loginButton =
        this.shadowRoot.getElementById("loginButton");

        this.accessMessage =
        this.shadowRoot.getElementById("accessMessage");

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

        this.menuButton.addEventListener("click", () => {
            this.togglePanel(this.menu, this.menuButton);
        });

        this.sessionButton.addEventListener("click", () => {
            this.togglePanel(
                this.sessionPanel,
                this.sessionButton
            );
        });

        this.logoutButton.addEventListener("click", () => {
            this.logout();
        });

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
    }

    togglePanel(panel, button) {

        const opening = panel.hidden;

        this.menu.hidden = true;
        this.sessionPanel.hidden = true;

        this.menuButton.setAttribute("aria-expanded", "false");
        this.sessionButton.setAttribute("aria-expanded", "false");

        if (opening) {
            panel.hidden = false;
            button.setAttribute("aria-expanded", "true");
        }
    }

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

            this.notifyAuthChange(true, user);

            this.updateSessionIcon(true);

            this.loginButton.hidden = true;
            this.logoutButton.hidden = false;
            this.accessMessage.hidden = true;

        }
        catch {

            this.sessionName.textContent =
            "Usuario no autenticado";

            this.sessionStatus.textContent =
            "No hay una sesión activa";

            this.notifyAuthChange(false);

            this.updateSessionIcon(false);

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
                        "Content-Type": "application/json",
                        "Accept": "application/json"
                    },

                    credentials: "include",

                    body: JSON.stringify({
                        username: username,
                        password: password
                    })
                }
            );

            // Leer primero la respuesta como texto.
            const responseText = await response.text();

            // Comprobar que el servidor devolvió JSON.
            let result;

            try {
                result = JSON.parse(responseText);
            }
            catch {
                throw new Error(
                    `El servidor devolvió una respuesta no JSON. ` +
                    `HTTP ${response.status}. URL: ${response.url}`
                );
            }

            // Comprobar el resultado HTTP.
            if (!response.ok) {

                throw new Error(
                    result.message ||
                    `Error de autenticación. HTTP ${response.status}.`
                );
            }

            // Actualizar la interfaz.
            this.sessionName.textContent =
            result.fullName || result.username;

            this.notifyAuthChange(true, result);

            this.sessionStatus.textContent =
            "Sesión iniciada";

            this.updateSessionIcon(true);

            this.loginButton.hidden = true;
            this.logoutButton.hidden = false;
            this.accessMessage.hidden = true;

            this.loginDialog.close();

        }
        catch (error) {

            this.loginMessage.textContent =
            error.message;

            console.error("Error de inicio de sesión:", error);

        }
        finally {

            this.submitLoginButton.disabled = false;

        }
    }

    async logout() {

        try {

            const response = await fetch(
                `${this.apiBase}/auth/logout`,
                {
                    method: "POST",
                    credentials: "include"
                }
            );

            if (!response.ok) {
                throw new Error("No fue posible cerrar sesión");
            }

            window.location.reload();

        }
        catch (error) {

            this.sessionStatus.textContent =
            error.message;
        }
    }

    notifyAuthChange(authenticated, user = null) {

        this.dispatchEvent(
            new CustomEvent("comercio-auth-change", {
                bubbles: true,
                composed: true,
                detail: {
                    authenticated,
                    user
                }
            })
        );
    }

    updateSessionIcon(authenticated) {

        this.sessionIcon.className = authenticated
        ? "session-icon"
        : "session-icon inactive";

        this.sessionIcon.innerHTML = `
        <svg
        viewBox="0 0 24 24"
        fill="none"
        stroke="#ffffff"
        stroke-width="1.6"
        stroke-linecap="round"
        stroke-linejoin="round">

        <circle cx="12" cy="12" r="9"></circle>

        <circle cx="12" cy="10" r="3"></circle>

        <path d="M6.8 18.2a6 6 0 0 1 10.4 0"></path>

        </svg>
        `;
    }
}

customElements.define(
    "comercio-header",
    ComercioHeader
);
