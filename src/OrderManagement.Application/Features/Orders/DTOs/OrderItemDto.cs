namespace OrderManagement.Application.Features.Orders.DTOs;

public sealed record OrderItemDto(Guid Id, Guid OrderId, string ProductName, int Quantity, decimal UnitPrice, decimal SubTotal);
