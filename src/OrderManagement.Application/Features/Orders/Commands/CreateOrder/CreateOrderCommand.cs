using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Features.Orders.Commands.CreateOrder;

public sealed record CreateOrderCommand(
    Guid CustomerId,
    IReadOnlyCollection<CreateOrderItemRequest> Items,
    DiscountType DiscountType = DiscountType.None,
    decimal DiscountValue = 0) : IRequest<ApiResponse<OrderDto>>;
