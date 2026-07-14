import { customers } from "./customerStore.js";

export function refreshTable() {

    const tableBody = document.getElementById("customerTableBody");

    tableBody.innerHTML = "";
    debugger
    if (customers.length > 0) {
        document.getElementById("emptyMessage").classList.add("d-none")
    }

    customers.forEach((customer, index) => {

        const row = document.createElement("tr");

        row.innerHTML = `
            <th scope="row">${index + 1}</th>
            <td>${customer.name}</td>
            <td>${customer.email}</td>
            <td><a  class="btn btn-primary" href="/Customer/OrderCustomer/${customer.id}">View Orders</a></td>
        `;

        tableBody.appendChild(row);

    });

}