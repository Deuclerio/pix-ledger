using PixLedger.Application.Abstractions;
using PixLedger.Domain.Entities;

namespace PixLedger.Infrastructure.Persistence;

public sealed class OutboxStore : IOutboxStore
{
    private readonly PixLedgerDbContext _db;

    public OutboxStore(PixLedgerDbContext db) => _db = db;

    public Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default) =>
        _db.OutboxMessages.AddAsync(message, cancellationToken).AsTask();
}
