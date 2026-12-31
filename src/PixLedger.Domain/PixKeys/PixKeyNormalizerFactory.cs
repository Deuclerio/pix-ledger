using PixLedger.Domain.Enums;
using PixLedger.Domain.Exceptions;

namespace PixLedger.Domain.PixKeys;

public sealed class PixKeyNormalizerFactory
{
    private readonly IReadOnlyDictionary<PixKeyType, IPixKeyNormalizer> _normalizers;

    public PixKeyNormalizerFactory(IEnumerable<IPixKeyNormalizer> normalizers)
    {
        _normalizers = normalizers.ToDictionary(x => x.Type);
    }

    public static PixKeyNormalizerFactory CreateDefault() =>
        new(
        [
            new CpfPixKeyNormalizer(),
            new EmailPixKeyNormalizer(),
            new PhonePixKeyNormalizer(),
            new EvpPixKeyNormalizer()
        ]);

    public string Normalize(PixKeyType type, string raw)
    {
        if (!_normalizers.TryGetValue(type, out var normalizer))
        {
            throw new DomainException("Tipo de chave PIX não suportado.");
        }

        return normalizer.Normalize(raw);
    }
}
