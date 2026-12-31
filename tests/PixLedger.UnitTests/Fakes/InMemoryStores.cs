using PixLedger.Application.Abstractions;
using PixLedger.Domain.Entities;

namespace PixLedger.UnitTests.Fakes;

internal sealed class InMemoryUnitOfWork : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);
}

internal sealed class InMemoryAccountRepository : IAccountRepository
{
    public List<Account> Items { get; } = [];

    public Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        Items.Add(account);
        return Task.CompletedTask;
    }

    public Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(x => x.Id == id));

    public Task<Account?> GetByDocumentAsync(string document, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(x => x.Document == document));
}

internal sealed class InMemoryPixKeyRepository : IPixKeyRepository
{
    public List<PixKey> Items { get; } = [];

    public Task AddAsync(PixKey pixKey, CancellationToken cancellationToken = default)
    {
        Items.Add(pixKey);
        return Task.CompletedTask;
    }

    public Task<PixKey?> GetByValueAsync(string value, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(x => x.Value == value));

    public Task<IReadOnlyList<PixKey>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<PixKey>>(Items.Where(x => x.AccountId == accountId).ToList());
}

internal sealed class InMemoryTransferRepository : ITransferRepository
{
    public List<PixTransfer> Items { get; } = [];

    public Task AddAsync(PixTransfer transfer, CancellationToken cancellationToken = default)
    {
        Items.Add(transfer);
        return Task.CompletedTask;
    }

    public Task<PixTransfer?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(x => x.IdempotencyKey == idempotencyKey));

    public Task<PixTransfer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(x => x.Id == id));
}

internal sealed class InMemoryLedgerRepository : ILedgerRepository
{
    public List<LedgerEntry> Items { get; } = [];

    public Task AddRangeAsync(IEnumerable<LedgerEntry> entries, CancellationToken cancellationToken = default)
    {
        Items.AddRange(entries);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<LedgerEntry>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<LedgerEntry>>(Items.Where(x => x.AccountId == accountId).ToList());
}

internal sealed class InMemoryOutboxStore : IOutboxStore
{
    public List<OutboxMessage> Items { get; } = [];

    public Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default)
    {
        Items.Add(message);
        return Task.CompletedTask;
    }
}
