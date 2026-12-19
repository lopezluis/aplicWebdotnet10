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

const cashSessionClosedPanel =
document.getElementById("cashSessionClosedPanel");

const cashSessionOpenPanel =
document.getElementById("cashSessionOpenPanel");

const cashSessionActionMessage =
document.getElementById("cashSessionActionMessage");

const openCashSessionForm =
document.getElementById("openCashSessionForm");

const openingAmountInput =
document.getElementById("openingAmount");

const openCashSessionButton =
document.getElementById("openCashSessionButton");

const closeCashSessionForm =
document.getElementById("closeCashSessionForm");

const closingAmountInput =
document.getElementById("closingAmount");

const closeCashSessionButton =
document.getElementById("closeCashSessionButton");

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

const productSearchForm =
document.getElementById("productSearchForm");

const productBarcode =
document.getElementById("productBarcode");

const addProductButton =
document.getElementById("addProductButton");

const productSearchMessage =
document.getElementById("productSearchMessage");

const saleItemsBody =
document.getElementById("saleItemsBody");

const saleSubtotal =
document.getElementById("saleSubtotal");

const saleDiscount =
document.getElementById("saleDiscount");

const saleVat =
document.getElementById("saleVat");

const saleTotal =
document.getElementById("saleTotal");

const salePayments = document.getElementById("salePayments");

const addPaymentButton = document.getElementById("addPaymentButton");

const salePaidAmount =
document.getElementById("salePaidAmount");

const salePendingAmount =
document.getElementById("salePendingAmount");

const salePaymentMessage =
document.getElementById("salePaymentMessage");

const confirmSaleButton =
document.getElementById("confirmSaleButton");

const cancelSaleButton =
document.getElementById("cancelSaleButton");

const saleCustomer =
document.getElementById("saleCustomer");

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
// Estado de la venta
// --------------------------------------------------

let saleItems = [];

let currentSaleTotal = 0;

// --------------------------------------------------
// Mensajes
// --------------------------------------------------

function showMessage(element, message, type = "")
{
    if (!element) {
        return;
    }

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

        return data.error ||
        data.message ||
        data.detail ||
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
// Mostrar sesión de caja abierta
// --------------------------------------------------

function showOpenCashSession(session)
{
    cashSessionClosedPanel.hidden = true;
    cashSessionOpenPanel.hidden = false;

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

    resetSaleForm();

    productBarcode.focus();

    showMessage(
        cashSessionMessage,
        "La caja tiene una sesión abierta.",
        "success"
    );

    showMessage(cashSessionActionMessage, "");

    openCashSessionForm.reset();
    closeCashSessionForm.reset();
}

// --------------------------------------------------
// Mostrar caja cerrada
// --------------------------------------------------

function showClosedCashSession(message, type = "")
{
    cashSessionOpenPanel.hidden = true;
    cashSessionClosedPanel.hidden = false;

    cashSessionInformation.hidden = true;
    posWorkspace.hidden = true;

    showMessage(cashSessionMessage, message, type);
    showMessage(cashSessionActionMessage, "");

    closeCashSessionForm.reset();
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

    showMessage(
        loginMessage,
        "Verificando credenciales..."
    );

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
    cashSessionClosedPanel.hidden = true;
    cashSessionOpenPanel.hidden = true;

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

            showClosedCashSession(
                "No hay una sesión de caja abierta. Debés abrir la caja antes de realizar ventas.",
                "error"
            );

            return;
        }

        showOpenCashSession(session);

    } catch (error) {

        console.error("Error al consultar la caja:", error);

        cashSessionClosedPanel.hidden = true;
        cashSessionOpenPanel.hidden = true;

        cashSessionInformation.hidden = true;
        posWorkspace.hidden = true;

        showMessage(
            cashSessionMessage,
            `No fue posible consultar la caja: ${error.message}`,
            "error"
        );
    }
}

// --------------------------------------------------
// Validar monto ingresado
// --------------------------------------------------

function getAmount(input)
{
    const amount = input.valueAsNumber;

    if (!Number.isFinite(amount) || amount < 0) {
        throw new Error("Ingresá un monto válido.");
    }

    return amount;
}

// --------------------------------------------------
// Abrir caja
// --------------------------------------------------

async function openCashSession(event)
{
    event.preventDefault();

    if (!openCashSessionForm.reportValidity()) {
        return;
    }

    openCashSessionButton.disabled = true;

    showMessage(
        cashSessionMessage,
        "Abriendo caja..."
    );

    try {

        const openingAmount = getAmount(openingAmountInput);

        const response = await fetch(
            `${API_BASE_URL}/cash-sessions/open`,
            {
                method: "POST",
                credentials: "include",
                headers: {
                    "Content-Type": "application/json",
                    "Accept": "application/json"
                },
                body: JSON.stringify({
                    openingAmount: openingAmount
                })
            }
        );

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        const session = await response.json();

        showOpenCashSession(session);

        showMessage(
            cashSessionMessage,
            "La caja se abrió correctamente. Ya podés comenzar a registrar ventas.",
            "success"
        );

    } catch (error) {

        console.error("Error al abrir la caja:", error);

        showMessage(
            cashSessionMessage,
            `No fue posible abrir la caja: ${error.message}`,
            "error"
        );

    } finally {

        openCashSessionButton.disabled = false;
    }
}

// --------------------------------------------------
// Cerrar caja
// --------------------------------------------------

async function closeCashSession(event)
{
    event.preventDefault();

    if (!closeCashSessionForm.reportValidity()) {
        return;
    }

    closeCashSessionButton.disabled = true;

    showMessage(
        cashSessionActionMessage,
        "Cerrando caja..."
    );

    try {

        const closingAmount = getAmount(closingAmountInput);

        const response = await fetch(
            `${API_BASE_URL}/cash-sessions/close`,
            {
                method: "POST",
                credentials: "include",
                headers: {
                    "Content-Type": "application/json",
                    "Accept": "application/json"
                },
                body: JSON.stringify({
                    closingAmount: closingAmount
                })
            }
        );

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        await response.json();

        showClosedCashSession(
            "La caja se cerró correctamente. Para registrar nuevas ventas es necesario abrir otra sesión.",
            "success"
        );

    } catch (error) {

        console.error("Error al cerrar la caja:", error);

        showMessage(
            cashSessionActionMessage,
            `No fue posible cerrar la caja: ${error.message}`,
            "error"
        );

    } finally {

        closeCashSessionButton.disabled = false;
    }
}

// --------------------------------------------------
// Cerrar sesión de usuario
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

        showLogin(
            "Sesión cerrada correctamente.",
            "success"
        );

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

openCashSessionForm.addEventListener(
    "submit",
    openCashSession
);

closeCashSessionForm.addEventListener(
    "submit",
    closeCashSession
);

productSearchForm.addEventListener(
    "submit",
    searchAndAddProduct
);

addPaymentButton.addEventListener("click", addPaymentRow);

cancelSaleButton.addEventListener(
    "click",
    cancelSale
);

confirmSaleButton.addEventListener(
    "click",
    confirmSale
);

salePayments.addEventListener("input", event =>
{
    if (event.target.matches('input[name="paymentAmount"]'))
    {
        updatePaymentSummary();
    }
});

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

// --------------------------------------------------
// Buscar producto por código de barras
// --------------------------------------------------

async function getProductByBarcode(code)
{
    const response = await fetch(
        `${API_BASE_URL}/products/barcode/${encodeURIComponent(code)}`,
                                 {
                                     method: "GET",
                                     credentials: "include",
                                     headers: {
                                         "Accept": "application/json"
                                     }
                                 }
    );

    if (response.status === 404) {
        throw new Error(
            "No se encontró un producto activo con ese código de barras."
        );
    }

    if (!response.ok) {
        throw new Error(await getApiError(response));
    }

    return await response.json();
}

// --------------------------------------------------
// Redondear importes a dos decimales
// --------------------------------------------------

function roundAmount(value)
{
    return Math.round((value + Number.EPSILON) * 100) / 100;
}

// --------------------------------------------------
// Calcular importes de la venta
// --------------------------------------------------

function calculateSaleTotals()
{
    let subtotal = 0;
    let vat = 0;

    for (const item of saleItems) {

        const itemSubtotal = roundAmount(
            item.salePrice * item.quantity
        );

        let itemVat = 0;

        if (item.vatCategory === "TAXED") {

            itemVat = roundAmount(
                itemSubtotal * item.vatRate / 100
            );
        }

        subtotal += itemSubtotal;
        vat += itemVat;
    }

    subtotal = roundAmount(subtotal);
    vat = roundAmount(vat);

    const discount = 0;

    const total = roundAmount(
        subtotal - discount + vat
    );

    return {
        subtotal,
        discount,
        vat,
        total
    };
}

// --------------------------------------------------
// Dibujar detalle de la venta
// --------------------------------------------------

function renderSaleItems()
{
    saleItemsBody.replaceChildren();

    if (saleItems.length === 0) {

        const row = document.createElement("tr");
        const cell = document.createElement("td");

        cell.colSpan = 5;
        cell.textContent = "Todavía no se agregaron productos.";
        cell.style.padding = "28px 10px";
        cell.style.textAlign = "center";
        cell.style.color = "#777";

        row.appendChild(cell);
        saleItemsBody.appendChild(row);

        updateSaleSummary();

        return;
    }

    for (const item of saleItems) {

        const row = document.createElement("tr");

        row.style.borderBottom = "1px solid #ddd";

        // Producto

        const nameCell = document.createElement("td");

        nameCell.style.padding = "10px 6px";

        const name = document.createElement("strong");
        name.textContent = item.name;

        const code = document.createElement("small");
        code.textContent = item.code;
        code.style.display = "block";
        code.style.color = "#777";

        nameCell.append(name, code);

        // Precio unitario

        const priceCell = document.createElement("td");

        priceCell.textContent =
        currencyFormatter.format(item.salePrice);

        // Cantidad

        const quantityCell = document.createElement("td");

        const quantityInput = document.createElement("input");

        quantityInput.type = "number";
        quantityInput.min = "0.001";
        quantityInput.step = "0.001";
        quantityInput.max = String(item.stock);
        quantityInput.value = String(item.quantity);

        quantityInput.setAttribute(
            "aria-label",
            `Cantidad de ${item.name}`
        );

        quantityInput.style.width = "85px";
        quantityInput.style.padding = "6px";

        quantityInput.addEventListener("change", () => {

            const quantity = quantityInput.valueAsNumber;

            if (
                !Number.isFinite(quantity) ||
                quantity <= 0 ||
                quantity > item.stock
            ) {

                showMessage(
                    productSearchMessage,
                    `La cantidad debe ser mayor que cero y no superar el stock disponible (${item.stock}).`,
                            "error"
                );

                renderSaleItems();

                return;
            }

            item.quantity = quantity;

            showMessage(productSearchMessage, "");

            renderSaleItems();
        });

        quantityCell.appendChild(quantityInput);

        // Importe

        const amountCell = document.createElement("td");

        amountCell.style.textAlign = "right";

        amountCell.textContent = currencyFormatter.format(
            roundAmount(item.salePrice * item.quantity)
        );

        // Eliminar

        const removeCell = document.createElement("td");

        const removeButton = document.createElement("button");

        removeButton.type = "button";
        removeButton.textContent = "Eliminar";

        removeButton.setAttribute(
            "aria-label",
            `Eliminar ${item.name}`
        );

        removeButton.addEventListener("click", () => {

            saleItems = saleItems.filter(
                product => product.id !== item.id
            );

            renderSaleItems();

            showMessage(
                productSearchMessage,
                "Producto eliminado de la venta.",
                "success"
            );
        });

        removeCell.appendChild(removeButton);

        row.append(
            nameCell,
            priceCell,
            quantityCell,
            amountCell,
            removeCell
        );

        saleItemsBody.appendChild(row);
    }

    updateSaleSummary();
}

// --------------------------------------------------
// Actualizar resumen de venta
// --------------------------------------------------

function updateSaleSummary()
{
    const totals = calculateSaleTotals();

    saleSubtotal.textContent =
    currencyFormatter.format(totals.subtotal);

    saleDiscount.textContent =
    currencyFormatter.format(totals.discount);

    saleVat.textContent =
    currencyFormatter.format(totals.vat);

    saleTotal.textContent =
    currencyFormatter.format(totals.total);

    currentSaleTotal = totals.total;
    updatePaymentSummary();
}

// --------------------------------------------------
// Agregar producto a la venta
// --------------------------------------------------

function addProductToSale(product)
{
    if (!product.active) {
        throw new Error("El producto está inactivo.");
    }

    const existingItem = saleItems.find(
        item => item.id === product.id
    );

    if (existingItem) {

        const newQuantity = existingItem.quantity + 1;

        if (newQuantity > existingItem.stock) {
            throw new Error(
                `Stock insuficiente para ${existingItem.name}. Disponible: ${existingItem.stock}.`
            );
        }

        existingItem.quantity = newQuantity;

    } else {

        if (product.stock < 1) {
            throw new Error(
                `El producto ${product.name} no tiene stock disponible.`
            );
        }

        saleItems.push({

            id: product.id,
            code: product.code,
            barcode: product.barcode,
            name: product.name,
            unit: product.unit,

            salePrice: Number(product.salePrice),

                       vatRate: Number(product.vatRate),
                       vatCategory: product.vatCategory,

                       stock: Number(product.stock),

                       quantity: 1
        });
    }

    renderSaleItems();
}

// --------------------------------------------------
// Buscar e incorporar producto
// --------------------------------------------------

async function searchAndAddProduct(event)
{
    event.preventDefault();

    const code = productBarcode.value.trim();

    if (!code) {
        return;
    }

    addProductButton.disabled = true;

    showMessage(
        productSearchMessage,
        "Buscando producto..."
    );

    try {

        const product = await getProductByBarcode(code);

        addProductToSale(product);

        showMessage(
            productSearchMessage,
            `${product.name} agregado correctamente.`,
            "success"
        );

        productSearchForm.reset();

    } catch (error) {

        console.error("Error al agregar producto:", error);

        showMessage(
            productSearchMessage,
            error.message,
            "error"
        );

    } finally {

        addProductButton.disabled = false;

        productBarcode.focus();
    }
}

// ---------------------------------------------------------
// Agregar nueva forma de pago de un cliente a la venta
// ---------------------------------------------------------

function addPaymentRow()
{
    const row = document.createElement("div");

    row.className = "sale-payment";

    row.style.display = "grid";
    row.style.gridTemplateColumns =
    "minmax(0, 1fr) minmax(90px, 120px) auto";
    row.style.gap = "8px";
    row.style.marginBottom = "10px";

    const methodSelect = document.createElement("select");

    methodSelect.name = "paymentMethod";
    methodSelect.setAttribute("aria-label", "Medio de pago");

    const methods = [
        ["CASH", "Efectivo"],
        ["DEBIT_CARD", "Tarjeta de débito"],
        ["CREDIT_CARD", "Tarjeta de crédito"],
        ["TRANSFER", "Transferencia"],
        ["OTHER", "Otro"]
    ];

    methods.forEach(([value, label]) =>
    {
        const option = document.createElement("option");

        option.value = value;
        option.textContent = label;

        methodSelect.appendChild(option);
    });

    methodSelect.style.minWidth = "0";
    methodSelect.style.padding = "9px";

    const amountInput = document.createElement("input");

    amountInput.type = "number";
    amountInput.name = "paymentAmount";
    amountInput.min = "0";
    amountInput.step = "0.01";
    amountInput.placeholder = "Importe";
    amountInput.setAttribute("aria-label", "Importe del pago");

    amountInput.style.width = "100%";
    amountInput.style.minWidth = "0";
    amountInput.style.padding = "9px";

    const removeButton = document.createElement("button");

    removeButton.type = "button";
    removeButton.textContent = "×";
    removeButton.title = "Eliminar medio de pago";
    removeButton.setAttribute(
        "aria-label",
        "Eliminar medio de pago"
    );

    removeButton.style.padding = "6px 12px";
    removeButton.style.cursor = "pointer";

    removeButton.addEventListener("click", () =>
    {
        row.remove();
        updatePaymentSummary();
    });

    row.appendChild(methodSelect);
    row.appendChild(amountInput);
    row.appendChild(removeButton);

    salePayments.appendChild(row);

    methodSelect.focus();

    updatePaymentSummary();
}

// --------------------------------------------------------------
// Acualizar "Importe pagado" y "Pendiente" luego de agregar
// un medio de pago con el botón "Agregar otro medio de pago"
// --------------------------------------------------------------

function updatePaymentSummary()
{
    const paymentInputs = salePayments.querySelectorAll(
        'input[name="paymentAmount"]'
    );

    let paidAmount = 0;

    paymentInputs.forEach(input =>
    {
        const amount = Number(input.value);

        if (Number.isFinite(amount) && amount > 0)
        {
            paidAmount += amount;
        }
    });

    paidAmount = roundAmount(paidAmount);

    const pendingAmount = roundAmount(
        Math.max(0, currentSaleTotal - paidAmount)
    );

    const changeAmount = roundAmount(
        Math.max(0, paidAmount - currentSaleTotal)
    );

    salePaidAmount.textContent =
    currencyFormatter.format(paidAmount);

    salePendingAmount.textContent =
    currencyFormatter.format(pendingAmount);

    confirmSaleButton.disabled =
    saleItems.length === 0 || pendingAmount > 0;

    if (changeAmount > 0)
    {
        showMessage(
            salePaymentMessage,
            `Vuelto: ${currencyFormatter.format(changeAmount)}`
        );
    }
    else
    {
        showMessage(salePaymentMessage, "");
    }
}

// --------------------------------------------------
// finally en la función confirmSale
// no modifica el mensaje de error
// --------------------------------------------------

function salePendingAmountValue()
{
    const paymentInputs = salePayments.querySelectorAll(
        'input[name="paymentAmount"]'
    );

    let paidAmount = 0;

    paymentInputs.forEach(input => {

        const amount = Number(input.value);

        if (Number.isFinite(amount) && amount > 0) {
            paidAmount += amount;
        }
    });

    return roundAmount(
        Math.max(0, currentSaleTotal - paidAmount)
    );
}

// --------------------------------------------------
// Confirmar venta
// --------------------------------------------------

async function confirmSale()
{
    if (saleItems.length === 0) {
        showMessage(
            salePaymentMessage,
            "Agregá al menos un producto.",
            "error"
        );
        return;
    }

    const paymentInputs = salePayments.querySelectorAll(
        '.sale-payment'
    );

    const payments = [];
    let nonCashTotal = 0;

    try {

        paymentInputs.forEach(row => {

            const method = row.querySelector(
                'select[name="paymentMethod"]'
            ).value;

            const amountInput = row.querySelector(
                'input[name="paymentAmount"]'
            );

            const amount = amountInput.valueAsNumber;

            if (
                !Number.isFinite(amount) ||
                amount <= 0
            ) {
                throw new Error(
                    "Todos los medios de pago deben tener un importe mayor que cero."
                );
            }

            if (roundAmount(amount) !== amount) {
                throw new Error(
                    "Los importes de los pagos deben tener como máximo dos decimales."
                );
            }

            payments.push({
                paymentMethod: method,
                receivedAmount: amount,
                reference: null
            });

            if (method !== "CASH") {
                nonCashTotal += amount;
            }
        });

        if (payments.length === 0) {
            throw new Error(
                "Ingresá al menos un medio de pago."
            );
        }

        if (roundAmount(nonCashTotal) > currentSaleTotal) {
            throw new Error(
                "Los pagos que no son en efectivo no pueden superar el total de la venta."
            );
        }

        const receivedTotal = roundAmount(
            payments.reduce(
                (sum, payment) => sum + payment.receivedAmount,
                            0
            )
        );

        if (receivedTotal < currentSaleTotal) {
            throw new Error(
                "El importe recibido no alcanza para cubrir la venta."
            );
        }

        const request = {
            customerId: null,
            customerName: "Consumidor Final",
            customerTaxCondition: "CONSUMIDOR_FINAL",

            items: saleItems.map(item => ({
                productId: item.id,
                quantity: item.quantity
            })),

            payments: payments
        };

        confirmSaleButton.disabled = true;

        showMessage(
            salePaymentMessage,
            "Registrando venta..."
        );

        const response = await fetch(
            `${API_BASE_URL}/sales`,
            {
                method: "POST",
                credentials: "include",
                headers: {
                    "Content-Type": "application/json",
                    "Accept": "application/json"
                },
                body: JSON.stringify(request)
            }
        );

        if (!response.ok) {
            throw new Error(
                await getApiError(response)
            );
        }

        const result = await response.json();

        resetSaleForm();

        showMessage(
            salePaymentMessage,
            `La venta ${result.saleId} se registró correctamente.`,
            "success"
        );

        productBarcode.focus();

    } catch (error) {

        console.error(
            "Error al confirmar la venta:",
            error
        );

        showMessage(
            salePaymentMessage,
            `No fue posible confirmar la venta: ${error.message}`,
            "error"
        );

    } finally {

        confirmSaleButton.disabled =
        saleItems.length === 0 ||
        salePendingAmountValue() > 0;
    }
}

// --------------------------------------------------
// Reiniciar el formulario de una nueva venta
// --------------------------------------------------

function resetSaleForm()
{
    // Vaciar productos de la venta.
    saleItems = [];

    // Reiniciar el importe total.
    currentSaleTotal = 0;

    // Limpiar el mensaje de búsqueda de productos.
    showMessage(productSearchMessage, "");
    showMessage(salePaymentMessage, "");

    // Limpiar el código de barras.
    productSearchForm.reset();

    // Eliminar todos los medios de pago anteriores.
    salePayments.replaceChildren();

    // Actualizar detalle, totales y resumen de pagos.
    renderSaleItems();

    addPaymentRow();
}

// --------------------------------------------------
// Cancelar venta actual
// --------------------------------------------------

function cancelSale()
{
    if (saleItems.length === 0) {
        showMessage(
            salePaymentMessage,
            "No hay una venta para cancelar."
        );

        productBarcode.focus();

        return;
    }

    const confirmed = window.confirm(
        "¿Estás seguro de que deseas cancelar la venta actual?"
    );

    if (!confirmed) {
        productBarcode.focus();
        return;
    }

    resetSaleForm();

    // Incorporar nuevamente un medio de pago vacío.
    addPaymentRow();

    // Limpiar mensajes anteriores.
    showMessage(salePaymentMessage, "");
    showMessage(productSearchMessage, "");

    // Devolver el foco al código de barras.
    productBarcode.focus();
}

initialize();
