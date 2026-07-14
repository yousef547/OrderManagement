using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Features.Orders.Queries.SearchOrders;

public sealed record SearchOrdersQuery(
    string? CustomerName,
    OrderStatus? Status,
    DateTime? FromDate,
    DateTime? ToDate,
    decimal? MinTotal,
    decimal? MaxTotal,
    string? Keyword,
    int Page = 1,
    int PageSize = 20) : IRequest<ApiResponse<PagedResult<OrderDto>>>;
