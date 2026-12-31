using PixLedger.Domain.Exceptions;
using PixLedger.Domain.ValueObjects;
using Shouldly;

namespace PixLedger.UnitTests.Domain;

public class DocumentNumberTests
{
    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("39053344705")]
    public void Cpf_ShouldAcceptValidNumbers(string value)
    {
        var document = DocumentNumber.Cpf(value);
        document.Value.Length.ShouldBe(11);
    }

    [Theory]
    [InlineData("111.111.111-11")]
    [InlineData("123")]
    [InlineData("529.982.247-24")]
    public void Cpf_ShouldRejectInvalidNumbers(string value)
    {
        Should.Throw<DomainException>(() => DocumentNumber.Cpf(value));
    }
}
