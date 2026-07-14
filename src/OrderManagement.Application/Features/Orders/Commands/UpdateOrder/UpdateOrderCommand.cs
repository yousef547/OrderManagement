using MediatR;
using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Features.Orders.Commands.UpdateOrder;

public sealed record UpdateOrderCommand(
    Guid Id,
    IReadOnlyCollection<CreateOrderItemRequest> NewItems,
    IReadOnlyCollection<Guid> RemovedItemIds,
    DiscountType DiscountType = DiscountType.None,
    decimal DiscountValue = 0) : IRequest<ApiResponse<OrderDto>>;
