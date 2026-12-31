using PixLedger.Domain.Exceptions;

namespace PixLedger.Domain.ValueObjects;

public sealed record DocumentNumber
{
    public string Value { get; }

    private DocumentNumber(string value) => Value = value;

    public static DocumentNumber Cpf(string raw)
    {
        var digits = new string((raw ?? string.Empty).Where(char.IsDigit).ToArray());
        if (!IsValidCpf(digits))
        {
            throw new DomainException("CPF inválido.");
        }

        return new DocumentNumber(digits);
    }

    public static DocumentNumber FromPersisted(string value) => new(value);

    public static bool IsValidCpf(string digits)
    {
        if (digits.Length != 11 || digits.Distinct().Count() == 1)
        {
            return false;
        }

        var numbers = digits.Select(c => c - '0').ToArray();
        var first = CalculateDigit(numbers, 9, 10);
        var second = CalculateDigit(numbers, 10, 11);
        return numbers[9] == first && numbers[10] == second;
    }

    private static int CalculateDigit(int[] numbers, int length, int weightStart)
    {
        var sum = 0;
        for (var i = 0; i < length; i++)
        {
            sum += numbers[i] * (weightStart - i);
        }

        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}
