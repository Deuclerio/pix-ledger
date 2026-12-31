using PixLedger.Domain.Exceptions;

namespace PixLedger.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Brl(decimal amount)
    {
        if (amount <= 0)
        {
            throw new DomainException("O valor deve ser maior que zero.");
        }

        return new Money(decimal.Round(amount, 2, MidpointRounding.AwayFromZero), "BRL");
    }

    public static Money FromPersisted(decimal amount, string currency) => new(amount, currency);
}
