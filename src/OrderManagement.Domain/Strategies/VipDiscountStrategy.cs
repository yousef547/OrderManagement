using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Domain.Strategies;

public sealed class VipDiscountStrategy : IDiscountStrategy
{
     public decimal Apply(decimal total, decimal discountValue)
    {
        return total - (total * 20 / 100);
    }
}
