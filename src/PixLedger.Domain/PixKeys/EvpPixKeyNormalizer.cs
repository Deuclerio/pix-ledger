using PixLedger.Domain.Enums;
using PixLedger.Domain.Exceptions;

namespace PixLedger.Domain.PixKeys;

public sealed class EvpPixKeyNormalizer : IPixKeyNormalizer
{
    public PixKeyType Type => PixKeyType.Evp;

    public string Normalize(string raw)
    {
        if (!Guid.TryParse(raw, out var evp))
        {
            throw new DomainException("Chave aleatória PIX inválida.");
        }

        return evp.ToString("D");
    }
}
