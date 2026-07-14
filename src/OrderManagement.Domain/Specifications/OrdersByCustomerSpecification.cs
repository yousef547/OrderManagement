using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Specifications;

public sealed class OrdersByCustomerSpecification : BaseSpecification<Order>
{
    public OrdersByCustomerSpecification(Guid customerId)
        : base(order => order.CustomerId == customerId)
    {
        AddInclude(order => order.Customer);
        AddInclude(order => order.Items);
        ApplyOrderByDescending(order => order.OrderDate);
    }
}
