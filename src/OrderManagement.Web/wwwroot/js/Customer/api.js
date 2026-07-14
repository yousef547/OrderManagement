import { baseUrl } from "../Shared/url.js";
export async function getCustomers() {

    const response = await fetch(`${baseUrl}Customers`);

    if (!response.ok)
        throw new Error("Failed to load customers");

    return await response.json();
}

export async function getCustomerById(id) {

    const response = await fetch(`${baseUrl}Customers/${id}`);

    if (!response.ok)
        throw new Error("Failed to load customers");

    return await response.json();
}

export async function createCustomer(customer) {

    const response = await fetch(`${baseUrl}Customers`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(customer)
    });

    return response;
}