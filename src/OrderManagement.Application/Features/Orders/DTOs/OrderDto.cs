using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Features.Orders.DTOs;

public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    string? CustomerName,
    DateTime OrderDate,
    DiscountType DiscountType,
    decimal DiscountValue,
    decimal TotalAmount,
    OrderStatus Status,
    IReadOnlyCollection<OrderItemDto> Items);
