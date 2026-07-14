import { baseUrl } from "../Shared/url.js";

export async function createOrder(order) {

    return await fetch(`${baseUrl}orders`, {

        method: "POST",

        headers: {

            "Content-Type": "application/json"

        },

        body: JSON.stringify(order)

    });

}

export async function deleteOrderApi(id) {
    return await fetch(`${baseUrl}Orders/${id}`, {
        method: "DELETE",
        headers: {
            "Accept": "application/json"
        }
    });
     
}

export async function createOrderApi(params) {
    var url = `${baseUrl}orders/search?${params}`;
  return await fetch(url);
}