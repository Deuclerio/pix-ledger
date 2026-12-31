using PixLedger.Domain.Enums;
using PixLedger.Domain.Exceptions;
using PixLedger.Domain.PixKeys;
using Shouldly;

namespace PixLedger.UnitTests.Domain;

public class PixKeyNormalizerFactoryTests
{
    private readonly PixKeyNormalizerFactory _factory = PixKeyNormalizerFactory.CreateDefault();

    [Fact]
    public void Normalize_ShouldFormatPhoneWithCountryCode()
    {
        var value = _factory.Normalize(PixKeyType.Phone, "(27) 99882-8789");
        value.ShouldBe("+5527998828789");
    }

    [Fact]
    public void Normalize_ShouldLowercaseEmail()
    {
        var value = _factory.Normalize(PixKeyType.Email, "Maria.Silva@Banco.com");
        value.ShouldBe("maria.silva@banco.com");
    }

    [Fact]
    public void Normalize_ShouldRejectInvalidEvp()
    {
        Should.Throw<DomainException>(() => _factory.Normalize(PixKeyType.Evp, "nao-e-guid"));
    }
}
