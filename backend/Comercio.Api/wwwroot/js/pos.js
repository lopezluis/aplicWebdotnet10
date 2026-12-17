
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
