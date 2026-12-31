using PixLedger.Domain.Enums;

namespace PixLedger.Domain.Entities;

public sealed class LedgerEntry
{
    public Guid Id { get; private set; }
    public Guid TransferId { get; private set; }
    public Guid AccountId { get; private set; }
    public LedgerSide Side { get; private set; }
    public decimal Amount { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private LedgerEntry()
    {
    }

    public static LedgerEntry Create(Guid transferId, Guid accountId, LedgerSide side, decimal amount, DateTimeOffset now) =>
        new()
        {
            Id = Guid.NewGuid(),
            TransferId = transferId,
            AccountId = accountId,
            Side = side,
            Amount = amount,
            CreatedAt = now
        };
}
