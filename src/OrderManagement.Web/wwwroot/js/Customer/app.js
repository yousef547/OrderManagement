import { customers } from "./customerStore.js";
import { getCustomers, createCustomer } from "./api.js";
import { refreshTable } from "./customerTable.js";

loadCustomers();

async function loadCustomers() {

    const result = await getCustomers();

    customers.length = 0;
    customers.push(...result.data);

    refreshTable();
}

document.addEventListener("DOMContentLoaded", () => {

    const form = document.getElementById("customerForm");

    form.addEventListener("submit", async e => {

        e.preventDefault();

        if (!form.checkValidity()) {

            form.classList.add("was-validated");
            return;

        }

        const customer = {

            name: customerName.value.trim(),
            email: customerEmail.value.trim()

        };

        const response = await createCustomer(customer);

        const result = await response.json();

        if (!response.ok) {

            const error = document.querySelector(".alert-danger");

            error.textContent = result.message;
            error.classList.remove("d-none");

            return;
        }

        document.querySelector(".alert-success")
            .classList.remove("d-none");

        form.reset();

        form.classList.remove("was-validated");

        await loadCustomers();

    });

});