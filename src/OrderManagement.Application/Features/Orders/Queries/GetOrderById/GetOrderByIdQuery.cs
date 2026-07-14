using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;

namespace OrderManagement.Application.Features.Orders.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(Guid Id) : IRequest<ApiResponse<OrderDto>>;
