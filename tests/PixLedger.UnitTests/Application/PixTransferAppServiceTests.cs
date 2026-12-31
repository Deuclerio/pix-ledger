using PixLedger.Application.Contracts;
using PixLedger.Application.Services;
using PixLedger.Application.Validation;
using PixLedger.Domain.Enums;
using PixLedger.Domain.Exceptions;
using PixLedger.Domain.PixKeys;
using PixLedger.UnitTests.Fakes;
using Shouldly;

namespace PixLedger.UnitTests.Application;

public class PixTransferAppServiceTests
{
    private readonly InMemoryAccountRepository _accounts = new();
    private readonly InMemoryPixKeyRepository _keys = new();
    private readonly InMemoryTransferRepository _transfers = new();
    private readonly InMemoryLedgerRepository _ledger = new();
    private readonly InMemoryOutboxStore _outbox = new();
    private readonly AccountAppService _accountService;
    private readonly PixTransferAppService _transferService;

    public PixTransferAppServiceTests()
    {
        var clock = new FixedClock();
        var uow = new InMemoryUnitOfWork();
        _accountService = new AccountAppService(
            _accounts,
            _keys,
            uow,
            clock,
            PixKeyNormalizerFactory.CreateDefault(),
            new OpenAccountRequestValidator(),
            new RegisterPixKeyRequestValidator());

        _transferService = new PixTransferAppService(
            _accounts,
            _keys,
            _transfers,
            _ledger,
            _outbox,
            uow,
            clock,
            new TransferPixRequestValidator());
    }

    [Fact]
    public async Task Transfer_ShouldMoveBalanceAndWriteDoubleEntry()
    {
        var source = await _accountService.OpenAsync(new OpenAccountRequest("Maria Silva", "52998224725", 200));
        var destination = await _accountService.OpenAsync(new OpenAccountRequest("Joao Souza", "39053344705", 10));
        await _accountService.RegisterKeyAsync(destination.Id, new RegisterPixKeyRequest(PixKeyType.Email, "joao@banco.com"));

        var result = await _transferService.TransferAsync(
            "idem-1",
            new TransferPixRequest(source.Id, "joao@banco.com", 50));

        result.Status.ShouldBe(TransferStatus.Completed);
        (await _accountService.GetAsync(source.Id)).Balance.ShouldBe(150);
        (await _accountService.GetAsync(destination.Id)).Balance.ShouldBe(60);
        _ledger.Items.Count.ShouldBe(2);
        _outbox.Items.ShouldHaveSingleItem();
        _outbox.Items[0].Type.ShouldBe("PixTransferCompleted");
    }

    [Fact]
    public async Task Transfer_ShouldBeIdempotent()
    {
        var source = await _accountService.OpenAsync(new OpenAccountRequest("Maria Silva", "52998224725", 200));
        var destination = await _accountService.OpenAsync(new OpenAccountRequest("Joao Souza", "39053344705", 0));
        await _accountService.RegisterKeyAsync(destination.Id, new RegisterPixKeyRequest(PixKeyType.Cpf, "39053344705"));

        var first = await _transferService.TransferAsync("same-key", new TransferPixRequest(source.Id, "39053344705", 30));
        var second = await _transferService.TransferAsync("same-key", new TransferPixRequest(source.Id, "39053344705", 30));

        first.Id.ShouldBe(second.Id);
        (await _accountService.GetAsync(source.Id)).Balance.ShouldBe(170);
        _transfers.Items.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Transfer_ShouldRejectSameAccount()
    {
        var source = await _accountService.OpenAsync(new OpenAccountRequest("Maria Silva", "52998224725", 80));
        await _accountService.RegisterKeyAsync(source.Id, new RegisterPixKeyRequest(PixKeyType.Cpf, "52998224725"));

        var ex = await Should.ThrowAsync<DomainException>(() =>
            _transferService.TransferAsync("idem-self", new TransferPixRequest(source.Id, "52998224725", 10)));

        ex.Message.ShouldContain("mesma conta");
    }
}
