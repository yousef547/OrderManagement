using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Factories;

public static class OrderFactory
{
    public static Order Create(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        return new Order(customer.Id);
    }
   
}
