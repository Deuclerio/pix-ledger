using PixLedger.Domain.Enums;
using PixLedger.Domain.Exceptions;

namespace PixLedger.Domain.PixKeys;

public sealed class PhonePixKeyNormalizer : IPixKeyNormalizer
{
    public PixKeyType Type => PixKeyType.Phone;

    public string Normalize(string raw)
    {
        var digits = new string((raw ?? string.Empty).Where(char.IsDigit).ToArray());
        if (digits.StartsWith("55", StringComparison.Ordinal) && digits.Length is 12 or 13)
        {
            digits = digits[2..];
        }

        if (digits.Length is not (10 or 11))
        {
            throw new DomainException("Telefone inválido para chave PIX.");
        }

        return $"+55{digits}";
    }
}
