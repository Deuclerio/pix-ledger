using System.Text.Json;
using FluentValidation;
using PixLedger.Application.Abstractions;
using PixLedger.Application.Contracts;
using PixLedger.Domain.Entities;
using PixLedger.Domain.Enums;
using PixLedger.Domain.Exceptions;
using PixLedger.Domain.ValueObjects;

namespace PixLedger.Application.Services;

public sealed class PixTransferAppService
{
    private readonly IAccountRepository _accounts;
    private readonly IPixKeyRepository _keys;
    private readonly ITransferRepository _transfers;
    private readonly ILedgerRepository _ledger;
    private readonly IOutboxStore _outbox;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly IValidator<TransferPixRequest> _validator;

    public PixTransferAppService(
        IAccountRepository accounts,
        IPixKeyRepository keys,
        ITransferRepository transfers,
        ILedgerRepository ledger,
        IOutboxStore outbox,
        IUnitOfWork unitOfWork,
        IClock clock,
        IValidator<TransferPixRequest> validator)
    {
        _accounts = accounts;
        _keys = keys;
        _transfers = transfers;
        _ledger = ledger;
        _outbox = outbox;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _validator = validator;
    }

    public async Task<TransferResponse> TransferAsync(
        string idempotencyKey,
        TransferPixRequest request,
        CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new DomainException("Informe o cabeçalho Idempotency-Key.");
        }

        var existing = await _transfers.GetByIdempotencyKeyAsync(idempotencyKey.Trim(), cancellationToken);
        if (existing is not null)
        {
            return Map(existing);
        }

        var source = await _accounts.GetByIdAsync(request.SourceAccountId, cancellationToken)
            ?? throw new DomainException("Conta de origem não encontrada.");

        var destinationKey = await ResolveDestinationKeyAsync(request.DestinationKey, cancellationToken);
        var destination = await _accounts.GetByIdAsync(destinationKey.AccountId, cancellationToken)
            ?? throw new DomainException("Conta de destino não encontrada.");

        var amount = Money.Brl(request.Amount);
        source.Debit(amount);
        destination.Credit(amount);

        var transfer = PixTransfer.Complete(
            idempotencyKey,
            source.Id,
            destination.Id,
            destinationKey.Value,
            amount,
            _clock.UtcNow);

        await _transfers.AddAsync(transfer, cancellationToken);
        await _ledger.AddRangeAsync(
        [
            LedgerEntry.Create(transfer.Id, source.Id, LedgerSide.Debit, amount.Amount, transfer.CreatedAt),
            LedgerEntry.Create(transfer.Id, destination.Id, LedgerSide.Credit, amount.Amount, transfer.CreatedAt)
        ], cancellationToken);

        var payload = JsonSerializer.Serialize(new
        {
            transfer.Id,
            transfer.SourceAccountId,
            transfer.DestinationAccountId,
            transfer.Amount,
            transfer.Currency,
            transfer.CreatedAt
        });

        await _outbox.AddAsync(OutboxMessage.Create("PixTransferCompleted", payload, transfer.CreatedAt), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(transfer);
    }

    public async Task<TransferResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var transfer = await _transfers.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Transferência não encontrada.");
        return Map(transfer);
    }

    public async Task<IReadOnlyList<LedgerEntryResponse>> ListLedgerAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        _ = await _accounts.GetByIdAsync(accountId, cancellationToken)
            ?? throw new DomainException("Conta não encontrada.");

        var entries = await _ledger.ListByAccountAsync(accountId, cancellationToken);
        return entries
            .Select(e => new LedgerEntryResponse(e.Id, e.TransferId, e.Side, e.Amount, e.CreatedAt))
            .ToList();
    }

    private async Task<PixKey> ResolveDestinationKeyAsync(string rawKey, CancellationToken cancellationToken)
    {
        var candidates = new[]
        {
            rawKey.Trim(),
            rawKey.Trim().ToLowerInvariant(),
            new string(rawKey.Where(char.IsDigit).ToArray())
        };

        foreach (var candidate in candidates.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct())
        {
            var found = await _keys.GetByValueAsync(candidate, cancellationToken);
            if (found is not null)
            {
                return found;
            }
        }

        if (rawKey.Contains('@'))
        {
            var email = rawKey.Trim().ToLowerInvariant();
            var found = await _keys.GetByValueAsync(email, cancellationToken);
            if (found is not null)
            {
                return found;
            }
        }

        throw new DomainException("Chave PIX de destino não encontrada.");
    }

    private static TransferResponse Map(PixTransfer transfer) =>
        new(
            transfer.Id,
            transfer.IdempotencyKey,
            transfer.SourceAccountId,
            transfer.DestinationAccountId,
            transfer.Amount,
            transfer.Status,
            transfer.CreatedAt);
}
