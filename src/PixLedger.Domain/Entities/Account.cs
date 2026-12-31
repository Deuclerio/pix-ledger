using PixLedger.Domain.Exceptions;
using PixLedger.Domain.ValueObjects;

namespace PixLedger.Domain.Entities;

public sealed class Account
{
    public Guid Id { get; private set; }
    public string HolderName { get; private set; } = string.Empty;
    public string Document { get; private set; } = string.Empty;
    public decimal Balance { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Account()
    {
    }

    public static Account Open(string holderName, string document, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(holderName) || holderName.Trim().Length < 3)
        {
            throw new DomainException("Nome do titular deve ter ao menos 3 caracteres.");
        }

        var cpf = DocumentNumber.Cpf(document);
        return new Account
        {
            Id = Guid.NewGuid(),
            HolderName = holderName.Trim(),
            Document = cpf.Value,
            Balance = 0m,
            CreatedAt = now
        };
    }

    public void Credit(Money amount)
    {
        Balance += amount.Amount;
    }

    public void Debit(Money amount)
    {
        if (Balance < amount.Amount)
        {
            throw new DomainException("Saldo insuficiente para a transferência.");
        }

        Balance -= amount.Amount;
    }
}
