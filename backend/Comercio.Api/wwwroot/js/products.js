"use strict";

// --------------------------------------------------
// Estado de la pantalla
// --------------------------------------------------

const state = {
    page: 1,
    pageSize: 20,
    totalPages: 0,
    totalItems: 0,
    items: [],
    search: "",
    controller: null,
    categories: [],
    editingId: null,
    sortBy: null,
    sortDirection: "none"
};

// --------------------------------------------------
// Referencias HTML
// --------------------------------------------------

const searchInput = document.getElementById("searchInput");
const pageSizeSelect = document.getElementById("pageSize");
const tableBody = document.getElementById("productsTableBody");
const statusMessage = document.getElementById("statusMessage");
const paginationInfo = document.getElementById("paginationInfo");
const currentPage = document.getElementById("currentPage");

const previousPageButton = document.getElementById("previousPage");
const nextPageButton = document.getElementById("nextPage");

const newProductButton = document.getElementById("newProductButton");
const productFormPanel = document.getElementById("productFormPanel");
const productForm = document.getElementById("productForm");
const formTitle = document.getElementById("formTitle");
const formMessage = document.getElementById("formMessage");
const saveProductButton = document.getElementById("saveProductButton");
const cancelFormButton = document.getElementById("cancelFormButton");
const categorySelect = document.getElementById("categoryId");

// --------------------------------------------------
// Formateadores
// --------------------------------------------------

const currencyFormatter = new Intl.NumberFormat("es-AR", {
    style: "currency",
    currency: "ARS"
});

const numberFormatter = new Intl.NumberFormat("es-AR", {
    maximumFractionDigits: 3
});

// --------------------------------------------------
// Mensajes
// --------------------------------------------------

function showMessage(element, message, type = "") {

    element.textContent = message;
    element.className = "status-message";

    if (type) {
        element.classList.add(type);
    }
}

// --------------------------------------------------
// Manejo de errores de la API
// --------------------------------------------------

async function getApiError(response) {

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
// Cargar categorías
// --------------------------------------------------

async function loadCategories() {

    const response = await fetch("https://www.luislopez.com.ar/comercioLu/api/categories", {
        headers: {
            "Accept": "application/json"
        }
    });

    if (!response.ok) {
        throw new Error(await getApiError(response));
    }

    state.categories = await response.json();

    categorySelect.replaceChildren();

    const emptyOption = document.createElement("option");

    emptyOption.value = "";
    emptyOption.textContent = "Sin categoría";

    categorySelect.appendChild(emptyOption);

    for (const category of state.categories) {

        const option = document.createElement("option");

        option.value = category.id;
        option.textContent = category.name;

        categorySelect.appendChild(option);
    }
}

// --------------------------------------------------
// Mostrar u ocultar formulario
// --------------------------------------------------

function openProductForm() {

    productFormPanel.hidden = false;

    productFormPanel.scrollIntoView({
        behavior: "smooth",
        block: "start"
    });
}

function closeProductForm() {

    productFormPanel.hidden = true;

    state.editingId = null;

    productForm.reset();

    formTitle.textContent = "Nuevo producto";
    saveProductButton.textContent = "Guardar";

    showMessage(formMessage, "");
}

// --------------------------------------------------
// Nuevo producto
// --------------------------------------------------

function newProduct() {

    state.editingId = null;

    productForm.reset();

    formTitle.textContent = "Nuevo producto";
    saveProductButton.textContent = "Guardar";

    showMessage(formMessage, "");

    openProductForm();

    document.getElementById("code").focus();
}

// --------------------------------------------------
// Obtener un producto para modificar
// --------------------------------------------------

async function editProduct(id) {

    showMessage(statusMessage, "Consultando producto...");

    try {

        const response = await fetch(`https://www.luislopez.com.ar/comercioLu/api/products/${id}`, {
            headers: {
                "Accept": "application/json"
            }
        });

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        const product = await response.json();

        state.editingId = product.id;

        document.getElementById("categoryId").value =
        product.categoryId ?? "";

        document.getElementById("code").value =
        product.code;

        document.getElementById("barcode").value =
        product.barcode ?? "";

        document.getElementById("name").value =
        product.name;

        document.getElementById("description").value =
        product.description ?? "";

        document.getElementById("unit").value =
        product.unit;

        document.getElementById("purchasePrice").value =
        product.purchasePrice;

        document.getElementById("salePrice").value =
        product.salePrice;

        document.getElementById("minStock").value =
        product.minStock;

        document.getElementById("vatRate").value =
        product.vatRate;

        document.getElementById("vatCategory").value =
        product.vatCategory;

        formTitle.textContent = "Modificar producto";
        saveProductButton.textContent = "Guardar cambios";

        showMessage(formMessage, "");
        showMessage(statusMessage, "");

        openProductForm();

    } catch (error) {

        showMessage(
            statusMessage,
            `No fue posible consultar el producto: ${error.message}`,
            "error"
        );
    }
}

// --------------------------------------------------
// Crear celda de tabla
// --------------------------------------------------

function createCell(value, className = "") {

    const cell = document.createElement("td");

    cell.textContent = value ?? "";

    if (className) {
        cell.className = className;
    }

    return cell;
}

// --------------------------------------------------
// Mostrar productos
// --------------------------------------------------

function renderProducts(products) {

    tableBody.replaceChildren();

    if (products.length === 0) {

        const row = document.createElement("tr");
        const cell = document.createElement("td");

        cell.colSpan = 6;
        cell.className = "empty-row";
        cell.textContent = "No se encontraron productos.";

        row.appendChild(cell);
        tableBody.appendChild(row);

        return;
    }

    for (const product of products) {

        const row = document.createElement("tr");

        row.appendChild(createCell(product.code));
        row.appendChild(createCell(product.name));
        row.appendChild(createCell(product.barcode || "—"));

        row.appendChild(
            createCell(
                currencyFormatter.format(product.salePrice),
                       "numeric"
            )
        );

        row.appendChild(
            createCell(
                numberFormatter.format(product.stock),
                       "numeric"
            )
        );

        const actionsCell = document.createElement("td");
        const editButton = document.createElement("button");
        const deleteButton = document.createElement("button");

        editButton.type = "button";
        editButton.className = "edit-button";
        editButton.textContent = "Modificar";
        editButton.dataset.id = product.id;

        editButton.addEventListener("click", (event) => {
            event.stopPropagation();
            editProduct(product.id);
        });

        deleteButton.type = "button";
        deleteButton.textContent = "Eliminar";
        deleteButton.className = "delete-button";
        deleteButton.dataset.id = product.id;

        deleteButton.addEventListener("click", (event) => {
            event.stopPropagation();
            deleteProduct(product.id, product.name);
        });

        actionsCell.appendChild(editButton);
        actionsCell.appendChild(deleteButton);
        row.appendChild(actionsCell);

        tableBody.appendChild(row);
    }
}

// --------------------------------------------------
// Paginación
// --------------------------------------------------

function updatePagination() {

    paginationInfo.textContent =
    `${state.totalItems} producto(s) encontrado(s)`;

    currentPage.textContent =
    state.totalPages === 0
    ? "Página 0 de 0"
    : `Página ${state.page} de ${state.totalPages}`;

    previousPageButton.disabled =
    state.page <= 1 || state.totalPages === 0;

    nextPageButton.disabled =
    state.page >= state.totalPages ||
    state.totalPages === 0;
}

// --------------------------------------------------
// Consultar productos
// --------------------------------------------------

async function loadProducts() {

    if (state.controller) {
        state.controller.abort();
    }

    const controller = new AbortController();

    state.controller = controller;

    const parameters = new URLSearchParams();

    parameters.set("page", state.page);
    parameters.set("pageSize", state.pageSize);
    if (state.sortBy !== null) {
        parameters.set("sortBy", state.sortBy);
    }
    parameters.set("sortDirection", state.sortDirection);

    if (state.search) {
        parameters.set("q", state.search);
    }

    try {

        showMessage(statusMessage, "Consultando productos...");

        const response = await fetch(
            `https://www.luislopez.com.ar/comercioLu/api/products?${parameters.toString()}`,
                                     {
                                         headers: {
                                             "Accept": "application/json"
                                         },
                                         signal: controller.signal
                                     }
        );

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        const result = await response.json();

        if (state.controller !== controller) {
            return;
        }

        state.items = result.items;
        state.totalItems = result.totalItems;
        state.totalPages = result.totalPages;

        renderProducts(result.items);
        updatePagination();

        showMessage(statusMessage, "");

    } catch (error) {

        if (error.name === "AbortError") {
            return;
        }

        console.error("Error al consultar productos:", error);

        tableBody.replaceChildren();

        state.items = [];
        state.totalItems = 0;
        state.totalPages = 0;

        updatePagination();

        showMessage(
            statusMessage,
            `No fue posible consultar los productos: ${error.message}`,
            "error"
        );

    } finally {

        if (state.controller === controller) {
            state.controller = null;
        }
    }
}

// --------------------------------------------------
// Preparar datos del formulario
// --------------------------------------------------

function getProductFormData() {

    const categoryValue = categorySelect.value;

    return {
        categoryId: categoryValue === ""
        ? null
        : Number(categoryValue),

        code: document.getElementById("code").value.trim(),

        barcode: document.getElementById("barcode").value.trim() || null,

        name: document.getElementById("name").value.trim(),

        description:
            document.getElementById("description").value.trim() || null,

        unit: document.getElementById("unit").value.trim(),

        purchasePrice: Number(
            document.getElementById("purchasePrice").value
        ),

        salePrice: Number(
            document.getElementById("salePrice").value
        ),

        minStock: Number(
            document.getElementById("minStock").value
        ),

        vatRate: Number(
            document.getElementById("vatRate").value
        ),

        vatCategory:
            document.getElementById("vatCategory").value
    };
}

// --------------------------------------------------
// Guardar producto: POST o PUT
// --------------------------------------------------

async function saveProduct(event) {

    event.preventDefault();

    if (!productForm.reportValidity()) {
        return;
    }

    const isEditing = state.editingId !== null;

    const url = isEditing
    ? `https://www.luislopez.com.ar/comercioLu/api/products/${state.editingId}`
    : "https://www.luislopez.com.ar/comercioLu/api/products";

    const method = isEditing ? "PUT" : "POST";

    const data = getProductFormData();

    saveProductButton.disabled = true;

    showMessage(formMessage, "Guardando producto...");

    try {

        const response = await fetch(url, {
            method,
            headers: {
                "Content-Type": "application/json",
                "Accept": "application/json"
            },
            body: JSON.stringify(data)
        });

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        closeProductForm();

        state.page = 1;

        await refreshProducts({
            resetPage: true
        });

        showMessage(
            statusMessage,
            isEditing
            ? "Producto modificado correctamente."
            : "Producto creado correctamente.",
            "success"
        );

    } catch (error) {

        console.error("Error al guardar producto:", error);

        showMessage(
            formMessage,
                `No fue posible guardar el producto: ${error.message}`,
                "error"
        );

    } finally {

        saveProductButton.disabled = false;
    }
}

// --------------------------------------------------
// Eventos
// --------------------------------------------------

let searchTimeout = null;

searchInput.addEventListener("input", () => {

    clearTimeout(searchTimeout);

    searchTimeout = setTimeout(() => {

        state.search = searchInput.value.trim();
        state.page = 1;

        //loadProducts();
        refreshProducts();

    }, 350);
});

pageSizeSelect.addEventListener("change", () => {

    state.pageSize = Number(pageSizeSelect.value);
    state.page = 1;

    //loadProducts();
    refreshProducts();
});

previousPageButton.addEventListener("click", () => {

    if (state.page > 1) {
        state.page--;
        //loadProducts();
        refreshProducts();
    }
});

nextPageButton.addEventListener("click", () => {

    if (state.page < state.totalPages) {
        state.page++;
        //loadProducts();
        refreshProducts();
    }
});

newProductButton.addEventListener("click", newProduct);

cancelFormButton.addEventListener("click", closeProductForm);

productForm.addEventListener("submit", saveProduct);

tableBody.addEventListener("click", event => {

    const button = event.target.closest("button[data-id]");

    if (!button) {
        return;
    }

    editProduct(button.dataset.id);
});

// --------------------------------------------------
// Inicialización
// --------------------------------------------------

async function initialize() {

    try {

        await loadCategories();

        //await loadProducts();
        await refreshProducts();

    } catch (error) {

        console.error("Error al inicializar la pantalla:", error);

        showMessage(
            statusMessage,
            `No fue posible inicializar la pantalla: ${error.message}`,
            "error"
        );
    }
}

function updateSortButtons() {
    document.querySelectorAll(".sort-button").forEach(button => {
        const column = button.dataset.sort;

        const active = state.sortBy === column &&
        state.sortDirection !== "none";

        button.classList.toggle("active", active);

        if (!active) {
            button.textContent = "↕";
            button.setAttribute("aria-label",
                                `Ordenar por ${column}`);
            return;
        }

        if (state.sortDirection === "asc") {
            button.textContent = "↑";
            button.setAttribute("aria-label",
                                `Orden ascendente por ${column}`);
        } else {
            button.textContent = "↓";
            button.setAttribute("aria-label",
                                `Orden descendente por ${column}`);
        }
    });
}

document.querySelectorAll(".sort-button").forEach(button => {
    button.addEventListener("click", () => {
        const column = button.dataset.sort;

        if (state.sortBy !== column) {
            // Nueva columna: comienza ascendente.
            state.sortBy = column;
            state.sortDirection = "asc";
        } else {
            // Misma columna: alterna los tres estados.
            const directions = {
                none: "asc",
                asc: "desc",
                desc: "none"
            };

            state.sortDirection =
            directions[state.sortDirection];

            if (state.sortDirection === "none") {
                state.sortBy = null;
            }
        }

        // Volvemos a la primera página.
        state.page = 1;

        updateSortButtons();
        //loadProducts();
        refreshProducts();
    });
});

async function deleteProduct(id, name) {
    const confirmed = confirm(
        `¿Deseás eliminar el producto "${name}"?`
    );

    if (!confirmed) {
        return;
    }

    try {
        const response = await fetch(`https://www.luislopez.com.ar/comercioLu/api/products/${id}`, {
            method: "DELETE"
        });

        if (!response.ok) {
            throw new Error(await getApiError(response));
        }

        // Si la página quedó vacía, retrocedemos una página.
        if (state.items.length === 1 && state.page > 1) {
            state.page--;
        }

        await refreshProducts();

        showStatusMessage(
            "Producto eliminado correctamente.",
            "success"
        );

    } catch (error) {
        showStatusMessage(
            `No fue posible eliminar el producto: ${error.message}`,
            "error"
        );
    }
}

async function refreshProducts(options = {}) {
    const {
        resetPage = false,
        showLoading = false
    } = options;

    if (resetPage) {
        state.page = 1;
    }

    if (showLoading) {
        showStatusMessage("Actualizando productos...", "info");
    }

    await loadProducts();
}

initialize();
