using System.Net.Mail;
using PixLedger.Domain.Enums;
using PixLedger.Domain.Exceptions;

namespace PixLedger.Domain.PixKeys;

public sealed class EmailPixKeyNormalizer : IPixKeyNormalizer
{
    public PixKeyType Type => PixKeyType.Email;

    public string Normalize(string raw)
    {
        var value = (raw ?? string.Empty).Trim().ToLowerInvariant();
        try
        {
            var address = new MailAddress(value);
            if (!string.Equals(address.Address, value, StringComparison.Ordinal))
            {
                throw new DomainException("E-mail inválido para chave PIX.");
            }
        }
        catch (FormatException)
        {
            throw new DomainException("E-mail inválido para chave PIX.");
        }

        return value;
    }
}
