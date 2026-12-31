using PixLedger.Domain.Enums;

namespace PixLedger.Application.Contracts;

public sealed record TransferResponse(
    Guid Id,
    string IdempotencyKey,
    Guid SourceAccountId,
    Guid DestinationAccountId,
    decimal Amount,
    TransferStatus Status,
    DateTimeOffset CreatedAt);
