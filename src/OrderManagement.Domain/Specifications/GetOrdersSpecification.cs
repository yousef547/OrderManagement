using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Specifications;

public sealed class GetOrdersSpecification : BaseSpecification<Order>
{
    public GetOrdersSpecification(int page, int pageSize, OrderStatus? status = null, string? sortBy = null, bool sortDescending = true, bool applyPaging = true)
        : base(order => status == null || order.Status == status)
    {
        AddInclude(order => order.Customer);
        AddInclude(order => order.Items);

        var orderBy = GetOrderExpression(sortBy);

        if (sortDescending)
        {
            ApplyOrderByDescending(orderBy);
        }
        else
        {
            ApplyOrderBy(orderBy);
        }

        if (applyPaging)
        {
            ApplyPaging((Math.Max(1, page) - 1) * Math.Max(1, pageSize), pageSize);
        }
    }

    private static System.Linq.Expressions.Expression<Func<Order, object>> GetOrderExpression(string? sortBy)
    {
        return sortBy?.Trim().ToUpperInvariant() switch
        {
            "TOTAL" or "TOTALAMOUNT" => order => order.TotalAmount,
            "STATUS" => order => order.Status,
            "CUSTOMER" or "CUSTOMERNAME" => order => order.Customer.Name,
            _ => order => order.OrderDate
        };
    }
}
