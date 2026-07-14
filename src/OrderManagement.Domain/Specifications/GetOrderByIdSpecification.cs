using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Specifications;

public sealed class GetOrderByIdSpecification : BaseSpecification<Order>
{
    public GetOrderByIdSpecification(Guid orderId)
        : base(order => order.Id == orderId)
    {
        AddInclude(order => order.Customer);
        AddInclude(order => order.Items);
    }
}
