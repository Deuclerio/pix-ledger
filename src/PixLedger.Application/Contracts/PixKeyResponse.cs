using PixLedger.Domain.Enums;

namespace PixLedger.Application.Contracts;

public sealed record PixKeyResponse(Guid Id, Guid AccountId, PixKeyType Type, string Value);
