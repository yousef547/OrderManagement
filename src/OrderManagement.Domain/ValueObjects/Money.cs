using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.ValueObjects;

public readonly record struct Money
{
    public Money(decimal amount, string currency)
    {
        if (amount < 0)
        {
            throw new BusinessRuleViolationException("Money amount cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new BusinessRuleViolationException("Currency is required.");
        }

        currency = currency.Trim().ToUpperInvariant();

        if (currency.Length != 3)
        {
            throw new BusinessRuleViolationException("Currency must be a valid ISO currency code.");
        }

        Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        Currency = currency;
    }

    public decimal Amount { get; }
    public string Currency { get; }

    public static Money Zero(string currency)
    {
        return new Money(0, currency);
    }
}
