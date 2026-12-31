using PixLedger.Domain.Enums;
using PixLedger.Domain.Exceptions;
using PixLedger.Domain.ValueObjects;

namespace PixLedger.Domain.Entities;

public sealed class PixTransfer
{
    public Guid Id { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    public Guid SourceAccountId { get; private set; }
    public Guid DestinationAccountId { get; private set; }
    public string DestinationKey { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "BRL";
    public TransferStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private PixTransfer()
    {
    }

    public static PixTransfer Complete(
        string idempotencyKey,
        Guid sourceAccountId,
        Guid destinationAccountId,
        string destinationKey,
        Money amount,
        DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new DomainException("A chave de idempotência é obrigatória.");
        }

        if (sourceAccountId == destinationAccountId)
        {
            throw new DomainException("Não é permitido transferir para a mesma conta.");
        }

        return new PixTransfer
        {
            Id = Guid.NewGuid(),
            IdempotencyKey = idempotencyKey.Trim(),
            SourceAccountId = sourceAccountId,
            DestinationAccountId = destinationAccountId,
            DestinationKey = destinationKey,
            Amount = amount.Amount,
            Currency = amount.Currency,
            Status = TransferStatus.Completed,
            CreatedAt = now
        };
    }
}
