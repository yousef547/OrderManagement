using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Domain.Strategies;

public static class DiscountStrategyFactory
{
     public static IDiscountStrategy Create(DiscountType type)
    {
        return type switch
        {
            DiscountType.Percentage => new PercentageDiscountStrategy(),
            DiscountType.Fixed => new FixedDiscountStrategy(),
            DiscountType.Vip => new VipDiscountStrategy(),
            _ => new NoDiscountStrategy()
        };
    }
}
