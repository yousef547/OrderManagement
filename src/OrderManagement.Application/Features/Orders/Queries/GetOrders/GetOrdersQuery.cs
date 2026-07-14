using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Features.Orders.Queries.GetOrders;

public sealed record GetOrdersQuery(
    int Page = 1,
    int PageSize = 20,
    OrderStatus? Status = null,
    string? SortBy = null,
    bool SortDescending = true) : IRequest<ApiResponse<PagedResult<OrderDto>>>;
