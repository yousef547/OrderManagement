import { baseUrl } from "../Shared/url.js";
import { DiscountType, Status } from "../Shared/enums.js";
import { deleteOrderApi, createOrderApi } from "./api.js";

function buildQuery(page = 1) {

    const query = new URLSearchParams();
    if (customerName.value.trim())
        query.append("customerName", customerName.value.trim());

    if (document.getElementById("status").value)
        query.append("status", document.getElementById("status").value);

    if (fromDate.value)
        query.append("fromDate", fromDate.value);

    if (toDate.value)
        query.append("toDate", toDate.value);

    if (minTotal.value)
        query.append("minTotal", minTotal.value);

    if (maxTotal.value)
        query.append("maxTotal", maxTotal.value);

    if (keyword.value.trim())
        query.append("keyword", keyword.value.trim());

    query.append("page", page);
    query.append("pageSize", 10);

    return query.toString();
}


async function loadOrders(page = 1) {
    const response = await createOrderApi(buildQuery(page))
    const result =
         await response.json();

    renderTable(result.data.items);

    renderPagination(
        result.data.page,
        result.data.totalPages);

}

function renderTable(data) {
    
    ordersBody.innerHTML = "";

    data.forEach(order => {

        ordersBody.insertAdjacentHTML(

            "beforeend",

            `
            <tr>

                <td>${order.customerName}</td>

                <td>${new Date(order.orderDate).toLocaleDateString("en-US") }</td>
                <td>${order.totalAmount}</td>
                <td>${Object.keys(Status).find(key => Status[key] === order.status) }</td>
                <td>${Object.keys(DiscountType).find(key => DiscountType[key] === order.discountType)} (${order.discountValue}}</td>
     
                <td>
                  <button
            type="button"
            class="btn btn-danger btn-sm btn-delete"
            data-id="${order.id}">

            Delete

        </button>
                </td>
            </tr>
            `);

    });

}
ordersBody.addEventListener("click", async  (e) => {

    const button = e.target.closest(".btn-delete");

    if (!button)
        return;

    await deleteOrder(button.dataset.id);

});

async function deleteOrder(id) {

    const result = await Swal.fire({
        title: "Do you want to delete this order?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Delete",
        cancelButtonText: "Cancel"
    });

    if (!result.isConfirmed)
        return;

    const response = await deleteOrderApi(id);

    if (response.ok) {

        await Swal.fire(
            "Deleted!",
            "Order deleted successfully.",
            "success"
        );

        loadOrders();
    }
    else {

        Swal.fire(
            "Error",
            "Failed to delete order.",
            "error"
        );
    }
}

function renderPagination(current, total) {
    pagination.innerHTML = "";

    for (let i = 1; i <= total; i++) {

        pagination.insertAdjacentHTML(

            "beforeend",

            `
            <li class="page-item ${i === current ? 'active' : ''}">

                <a
                    class="page-link"
                    data-page="${i}">

                    ${i}

                </a>

            </li>
            `);

    }

    document
        .querySelectorAll(".page-link")
        .forEach(x => {
            x.addEventListener("click", () => {
                loadOrders(
                    Number(x.dataset.page)
                );
            });
        });

}

btnSearch.addEventListener("click", () => {

    loadOrders();

});

btnReset.addEventListener("click", () => {

    document
        .querySelectorAll("input,select")
        .forEach(x => x.value = "");

    loadOrders();

});

loadOrders(1)