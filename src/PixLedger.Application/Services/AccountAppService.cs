using FluentValidation;
using PixLedger.Application.Abstractions;
using PixLedger.Application.Contracts;
using PixLedger.Domain.Entities;
using PixLedger.Domain.Exceptions;
using PixLedger.Domain.PixKeys;
using PixLedger.Domain.ValueObjects;

namespace PixLedger.Application.Services;

public sealed class AccountAppService
{
    private readonly IAccountRepository _accounts;
    private readonly IPixKeyRepository _keys;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly PixKeyNormalizerFactory _keyFactory;
    private readonly IValidator<OpenAccountRequest> _openValidator;
    private readonly IValidator<RegisterPixKeyRequest> _keyValidator;

    public AccountAppService(
        IAccountRepository accounts,
        IPixKeyRepository keys,
        IUnitOfWork unitOfWork,
        IClock clock,
        PixKeyNormalizerFactory keyFactory,
        IValidator<OpenAccountRequest> openValidator,
        IValidator<RegisterPixKeyRequest> keyValidator)
    {
        _accounts = accounts;
        _keys = keys;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _keyFactory = keyFactory;
        _openValidator = openValidator;
        _keyValidator = keyValidator;
    }

    public async Task<AccountResponse> OpenAsync(OpenAccountRequest request, CancellationToken cancellationToken = default)
    {
        await _openValidator.ValidateAndThrowAsync(request, cancellationToken);

        var document = DocumentNumber.Cpf(request.Document);
        var existing = await _accounts.GetByDocumentAsync(document.Value, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException("Já existe conta para este CPF.");
        }

        var account = Account.Open(request.HolderName, document.Value, _clock.UtcNow);
        if (request.InitialBalance > 0)
        {
            account.Credit(Money.Brl(request.InitialBalance));
        }

        await _accounts.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(account);
    }

    public async Task<AccountResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var account = await _accounts.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Conta não encontrada.");
        return Map(account);
    }

    public async Task<PixKeyResponse> RegisterKeyAsync(Guid accountId, RegisterPixKeyRequest request, CancellationToken cancellationToken = default)
    {
        await _keyValidator.ValidateAndThrowAsync(request, cancellationToken);

        _ = await _accounts.GetByIdAsync(accountId, cancellationToken)
            ?? throw new DomainException("Conta não encontrada.");

        var normalized = _keyFactory.Normalize(request.Type, request.Value);
        var existing = await _keys.GetByValueAsync(normalized, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException("Esta chave PIX já está registrada.");
        }

        var pixKey = PixKey.Register(accountId, request.Type, normalized, _clock.UtcNow);
        await _keys.AddAsync(pixKey, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return new PixKeyResponse(pixKey.Id, pixKey.AccountId, pixKey.Type, pixKey.Value);
    }

    public async Task<IReadOnlyList<PixKeyResponse>> ListKeysAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        _ = await _accounts.GetByIdAsync(accountId, cancellationToken)
            ?? throw new DomainException("Conta não encontrada.");

        var keys = await _keys.ListByAccountAsync(accountId, cancellationToken);
        return keys.Select(k => new PixKeyResponse(k.Id, k.AccountId, k.Type, k.Value)).ToList();
    }

    private static AccountResponse Map(Account account) =>
        new(account.Id, account.HolderName, account.Document, account.Balance, account.CreatedAt);
}
