using OrderManagement.Application.Features.Orders.DTOs;
using OrderManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.Features.Customers.DTOs
{
    public sealed record OrderCustomerDto(
    Guid Id,
    DateTime OrderDate,
    DiscountType DiscountType,
    decimal DiscountValue,
    decimal TotalAmount,
    OrderStatus Status);
}
