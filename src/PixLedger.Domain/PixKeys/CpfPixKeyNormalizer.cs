using PixLedger.Domain.Enums;
using PixLedger.Domain.ValueObjects;

namespace PixLedger.Domain.PixKeys;

public sealed class CpfPixKeyNormalizer : IPixKeyNormalizer
{
    public PixKeyType Type => PixKeyType.Cpf;

    public string Normalize(string raw) => DocumentNumber.Cpf(raw).Value;
}
