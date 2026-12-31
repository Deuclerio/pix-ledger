namespace PixLedger.Application.Contracts;

public sealed record AccountResponse(
    Guid Id,
    string HolderName,
    string Document,
    decimal Balance,
    DateTimeOffset CreatedAt);
