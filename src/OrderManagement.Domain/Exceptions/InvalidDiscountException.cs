namespace OrderManagement.Domain.Exceptions;

public sealed class InvalidDiscountException : DomainException
{
    public InvalidDiscountException(string message)
        : base(message)
    {
    }
}
