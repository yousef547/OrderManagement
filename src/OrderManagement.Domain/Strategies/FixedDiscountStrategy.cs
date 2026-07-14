using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Domain.Strategies;

public sealed class FixedDiscountStrategy : IDiscountStrategy
{
    public decimal Apply(decimal total, decimal discountValue)
    {
        return Math.Max(0, total - discountValue);
    }
}
