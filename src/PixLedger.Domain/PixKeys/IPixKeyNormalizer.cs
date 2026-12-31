using PixLedger.Domain.Enums;

namespace PixLedger.Domain.PixKeys;

public interface IPixKeyNormalizer
{
    PixKeyType Type { get; }
    string Normalize(string raw);
}
