using PixLedger.Domain.Enums;

namespace PixLedger.Application.Contracts;

public sealed record RegisterPixKeyRequest(PixKeyType Type, string Value);
