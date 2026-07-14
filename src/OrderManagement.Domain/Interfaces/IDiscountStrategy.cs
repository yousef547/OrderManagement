using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Interfaces;

public interface IDiscountStrategy
{
    decimal Apply(decimal total, decimal discountValue);
}
