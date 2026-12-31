namespace PixLedger.Application.Contracts;

public sealed record OpenAccountRequest(string HolderName, string Document, decimal InitialBalance);
