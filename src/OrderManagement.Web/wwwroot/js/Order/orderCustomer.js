import { baseUrl } from "../Shared/url.js";
import { DiscountType, Status } from "../Shared/enums.js";
import { getCustomerById } from "../Customer/api.js";
import { createOrder } from "./api.js";
const currencyFormatter = new Intl.NumberFormat("en-US", {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
});

const orderItemsBody = document.getElementById("orderItemsBody");
const customerId = document.getElementById("customerId");
const discountType = document.getElementById("discountType");
const discountValue = document.getElementById("discountValue");
const subtotalAmount = document.getElementById("subtotalAmount");
const discountAmount = document.getElementById("discountAmount");
const grandTotalAmount = document.getElementById("grandTotalAmount");
const orderMessage = document.getElementById("orderMessage");
const addItemButton = document.getElementById("addItemButton");
const submitOrderButton = document.getElementById("submitOrderButton");

// Adds a new editable order item row to the table.
function addItem() {
    const row = document.createElement("tr");

    row.innerHTML = `
        <td>
            <input type="text" class="form-control product-name" placeholder="Product name" required>
        </td>
        <td>
            <input type="number" class="form-control quantity" min="1" step="1" value="1" required>
        </td>
        <td>
            <input type="number" class="form-control unit-price" min="0" step="0.01" value="0" required>
        </td>
        <td>
            <input type="text" class="form-control row-total" value="0.00" readonly>
        </td>
        <td class="text-end">
            <button type="button" class="btn btn-outline-danger btn-sm delete-item">Delete</button>
        </td>
    `;

    orderItemsBody.appendChild(row);
    bindRowEvents(row);
    calculateRowTotal(row);
    calculateTotals();
}

// Removes an item row while keeping at least one row in the table.
function removeItem(button) {
    const rows = orderItemsBody.querySelectorAll("tr");

    if (rows.length === 1) {
        showMessage("At least one item must remain.", "warning");
        return;
    }

    button.closest("tr").remove();
    calculateTotals();
}

function buildOrderObject() {
    const items = Array.from(orderItemsBody.querySelectorAll("tr")).map(row => ({
        productName: row.querySelector(".product-name").value.trim(),
        quantity: Number(row.querySelector(".quantity").value) || 1,
        unitPrice: Number(row.querySelector(".unit-price").value) || 0
    }));

    return {
        customerId: customerId.value,
        items,
        discountType: Number(discountType.value),
        discountValue: Number(discountValue.value) || 0
    };
}



// Calculates and displays the total for one order item row.
function calculateRowTotal(row) {
    const quantity = Number(row.querySelector(".quantity").value) || 0;
    const unitPrice = Number(row.querySelector(".unit-price").value) || 0;
    const total = quantity * unitPrice;

    row.querySelector(".row-total").value = currencyFormatter.format(total);

    return total;
}

// Calculates subtotal, discount, grand total, and prepares the request object.
function calculateTotals() {
    const rows = Array.from(orderItemsBody.querySelectorAll("tr"));
    const subtotal = rows.reduce((sum, row) => sum + calculateRowTotal(row), 0);
    const discount = calculateDiscount(subtotal);
    const grandTotal = Math.max(subtotal - discount, 0);

    subtotalAmount.textContent = currencyFormatter.format(subtotal);
    discountAmount.textContent = currencyFormatter.format(discount);
    grandTotalAmount.textContent = currencyFormatter.format(grandTotal);

    return buildOrderObject();
}

// Builds the exact JSON shape expected by the Orders API.


// Sends the created order object to the Orders API.
async function submitOrder() {
    clearMessage();

    if (!validateOrder()) {
        return;
    }
    debugger
    var response = await createOrder(buildOrderObject());

    if (!response.ok) {
        showMessage("Order could not be submitted.", "danger");
        return;
    }

    showMessage("Order submitted successfully.", "success");
    loadCustomerById()
}

// Calculates the discount amount from the selected discount type.
function calculateDiscount(subtotal) {
    const type = Number(discountType.value);
    const value = Number(discountValue.value) || 0;

    if (type === 1) {
        return subtotal * Math.min(value, 100) / 100;
    }

    if (type === 2) {
        return Math.min(value, subtotal);
    }

    if (type === 3) {
        return (subtotal * 20 / 100);
    }

    return 0;
}

// Registers all row-level input and delete events.
function bindRowEvents(row) {
    row.querySelectorAll("input").forEach(input => {
        input.addEventListener("input", () => {
            calculateRowTotal(row);
            calculateTotals();
        });
    });

    row.querySelector(".delete-item").addEventListener("click", event => {
        removeItem(event.currentTarget);
    });
}

// Validates the order form before submitting to the API.
function validateOrder() {
    if (!customerId.value) {
        showMessage("Please select a customer.", "danger");
        customerId.focus();
        return false;
    }

    const invalidItem = Array.from(orderItemsBody.querySelectorAll("tr")).find(row => {
        const productName = row.querySelector(".product-name").value.trim();
        const quantity = Number(row.querySelector(".quantity").value);
        const unitPrice = Number(row.querySelector(".unit-price").value);

        return !productName || quantity <= 0 || unitPrice < 0;
    });

    if (invalidItem) {
        showMessage("Please enter valid product name, quantity, and unit price for every item.", "danger");
        return false;
    }

    return true;
}

// Displays a Bootstrap alert message.
function showMessage(message, type) {
    orderMessage.textContent = message;
    orderMessage.className = `alert alert-${type}`;
}

// Hides the Bootstrap alert message.
function clearMessage() {
    orderMessage.textContent = "";
    orderMessage.className = "alert d-none";
}

addItemButton.addEventListener("click", addItem);
submitOrderButton.addEventListener("click", submitOrder);
discountType.addEventListener("change", calculateTotals);
discountValue.addEventListener("input", calculateTotals);

addItem();

var dataCustomer = null


async function loadCustomerById() {
    debugger
    const result = await getCustomerById(customerId.value);
    dataCustomer = result.data;
    document.getElementById("nameCustomer").textContent = dataCustomer.name
    document.getElementById("emailCustomer").textContent = dataCustomer.email
    console.log(dataCustomer)
    refreshTable() 

}

loadCustomerById() 


export function refreshTable() {

    const tableBody = document.getElementById("customerTableBody");

    tableBody.innerHTML = "";
    debugger
    if (dataCustomer.orders.length > 0) {
        document.getElementById("emptyMessage").classList.add("d-none")
    }

    dataCustomer.orders.forEach((order) => {

        const row = document.createElement("tr");

        row.innerHTML = `
            <th scope="row">${order.id}</th>
            <th>${Object.keys(DiscountType).find(key => DiscountType[key] === order.discountType)} (${order. discountValue})</th>
            <td>${new Date(order.orderDate).toLocaleDateString("en-US") }</td>
            <td>${order.totalAmount}</td>
            <td>${Object.keys(Status).find(key => Status[key] === order.status) }</td>
        `;

        tableBody.appendChild(row);

    });

}





// import { getCustomerById } from "../Customer/api.js";

// import { createOrder } from "./api.js";

// import {
//     addItem
// } from "./orderItems.js";

// import {
//     calculateRowTotal,
//     calculateDiscount
// } from "./calculation.js";



// function calculateTotals() {

//     const rows = [...orderItemsBody.querySelectorAll("tr")];

//     const subtotal = rows.reduce((sum, row) => {

//         return sum + calculateRowTotal(row);

//     }, 0);

//     const discount = calculateDiscount(
//         subtotal,
//         Number(discountType.value),
//         Number(discountValue.value));

//     subtotalAmount.textContent = subtotal.toFixed(2);

//     discountAmount.textContent = discount.toFixed(2);

//     grandTotalAmount.textContent =
//         (subtotal - discount).toFixed(2);
// }

// addItem(
//     orderItemsBody,
//     calculateTotals);

// await createOrder(
//     buildOrderObject());