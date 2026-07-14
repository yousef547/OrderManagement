using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Specifications;

public sealed class SearchOrdersSpecification : BaseSpecification<Order>
{
    public SearchOrdersSpecification(
        string? searchText,
        int page,
        int pageSize,
        OrderStatus? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        decimal? minTotal = null,
        decimal? maxTotal = null,
        string? keyword = null,
        bool applyPaging = true)
        : base(order =>
            (string.IsNullOrWhiteSpace(searchText) || order.Customer.Name.Contains(searchText)) &&
            (status == null || order.Status == status) &&
            (fromDate == null || order.OrderDate >= fromDate) &&
            (toDate == null || order.OrderDate <= toDate) &&
            (minTotal == null || order.TotalAmount >= minTotal) &&
            (maxTotal == null || order.TotalAmount <= maxTotal) &&
            (string.IsNullOrWhiteSpace(keyword) ||
                order.Customer.Name.Contains(keyword) ||
                order.Items.Any(item => item.ProductName.Contains(keyword))))
    {
        AddInclude(order => order.Customer);
        AddInclude(order => order.Items);
        ApplyOrderByDescending(order => order.OrderDate);

        if (applyPaging)
        {
            ApplyPaging((Math.Max(1, page) - 1) * Math.Max(1, pageSize), pageSize);
        }
    }
}
