using PixLedger.Domain.Enums;

namespace PixLedger.Domain.Entities;

public sealed class PixKey
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public PixKeyType Type { get; private set; }
    public string Value { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private PixKey()
    {
    }

    public static PixKey Register(Guid accountId, PixKeyType type, string normalizedValue, DateTimeOffset now) =>
        new()
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            Type = type,
            Value = normalizedValue,
            CreatedAt = now
        };
}
