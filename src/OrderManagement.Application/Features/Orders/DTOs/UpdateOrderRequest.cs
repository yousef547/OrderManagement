using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Features.Orders.DTOs;

public sealed record UpdateOrderRequest(
    Guid Id,
    IReadOnlyCollection<CreateOrderItemRequest> NewItems,
    IReadOnlyCollection<Guid> RemovedItemIds,
    DiscountType DiscountType = DiscountType.None,
    decimal DiscountValue = 0);
