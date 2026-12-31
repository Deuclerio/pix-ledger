namespace PixLedger.Application.Contracts;

public sealed record TransferPixRequest(Guid SourceAccountId, string DestinationKey, decimal Amount);
