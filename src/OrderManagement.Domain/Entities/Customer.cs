using OrderManagement.Domain.Common;
using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.Entities;

public sealed class Customer : AggregateRoot
{
   private readonly List<Order> _orders = new();

   private Customer()
   {
       Name = string.Empty;
       Email = string.Empty;
   }

    public Customer(string name, string email)
    {
        Name = name;
        Email = email;
    }

    public string Name { get; private set; }

    public string Email { get; private set; }

    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

    public void Rename(string name)
    {
        Name = name;
    }

    public void ChangeEmail(string email)
    {
        Email = email;
    }
}
