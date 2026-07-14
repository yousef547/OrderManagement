using OrderManagement.Domain.Common;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Interfaces;
using OrderManagement.Domain.Strategies;

namespace OrderManagement.Domain.Entities;

public sealed class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = new();

    private Order() { }

    public Order(Guid customerId)
    {
        CustomerId = customerId;
        OrderDate = DateTime.UtcNow;
        Status = OrderStatus.Pending;
    }

    public Guid CustomerId { get; private set; }

    public Customer Customer { get; private set; } = null!;

    public DateTime OrderDate { get; private set; }

    public DiscountType DiscountType { get; private set; }

    public decimal DiscountValue { get; private set; }

    public decimal TotalAmount { get; private set; }

    public OrderStatus Status { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public void AddItem(string productName, int quantity, decimal price)
    {
        _items.Add(new OrderItem(productName, quantity, price));

        RecalculateTotal();
    }

    public void RemoveItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(x => x.Id == itemId);

        if (item is null)
            return;

        _items.Remove(item);

        RecalculateTotal();
    }

    public decimal CalculateSubTotal()
    {
        return _items.Sum(x => x.SubTotal);
    }

    public void ApplyDiscount(DiscountType type, decimal value)
    {
        DiscountType = type;
        DiscountValue = value;

        RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        var subtotal = CalculateSubTotal();

        var strategy = DiscountStrategyFactory.Create(DiscountType);

        TotalAmount = strategy.Apply(subtotal, DiscountValue);
    }
}
