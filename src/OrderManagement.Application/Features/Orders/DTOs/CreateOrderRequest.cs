using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Features.Orders.DTOs;

//public sealed record CreateOrderRequest(
//    Guid CustomerId,
//    IReadOnlyCollection<CreateOrderItemRequest> Items,
//    DiscountType DiscountType = DiscountType.None,
//    decimal DiscountValue = 0);

public sealed record CreateOrderItemRequest(string ProductName, int Quantity, decimal UnitPrice);
