using PixLedger.Domain.Entities;
using PixLedger.Domain.Exceptions;
using PixLedger.Domain.ValueObjects;
using Shouldly;

namespace PixLedger.UnitTests.Domain;

public class AccountTests
{
    [Fact]
    public void Debit_ShouldReduceBalance()
    {
        var account = Account.Open("Maria Silva", "52998224725", DateTimeOffset.UtcNow);
        account.Credit(Money.Brl(100));

        account.Debit(Money.Brl(40));

        account.Balance.ShouldBe(60);
    }

    [Fact]
    public void Debit_ShouldFailWhenBalanceIsInsufficient()
    {
        var account = Account.Open("Maria Silva", "52998224725", DateTimeOffset.UtcNow);
        account.Credit(Money.Brl(10));

        Should.Throw<DomainException>(() => account.Debit(Money.Brl(10.01m)))
            .Message.ShouldContain("Saldo insuficiente");
    }
}
