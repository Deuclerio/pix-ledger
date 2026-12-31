using PixLedger.Domain.Enums;

namespace PixLedger.Application.Contracts;

public sealed record LedgerEntryResponse(
    Guid Id,
    Guid TransferId,
    LedgerSide Side,
    decimal Amount,
    DateTimeOffset CreatedAt);
