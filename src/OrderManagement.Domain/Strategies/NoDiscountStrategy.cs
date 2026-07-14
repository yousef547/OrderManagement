using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Domain.Strategies;

public sealed class NoDiscountStrategy : IDiscountStrategy
{
      public decimal Apply(decimal total, decimal discountValue)
    {
        return total;
    }
}
