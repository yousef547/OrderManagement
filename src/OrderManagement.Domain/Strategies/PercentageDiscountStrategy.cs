using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Domain.Strategies;

public sealed class PercentageDiscountStrategy : IDiscountStrategy
{
     public decimal Apply(decimal total, decimal discountValue)
    {
        return total - (total * discountValue / 100);
    }
}
