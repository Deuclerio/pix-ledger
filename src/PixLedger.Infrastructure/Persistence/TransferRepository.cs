using Microsoft.EntityFrameworkCore;
using PixLedger.Application.Abstractions;
using PixLedger.Domain.Entities;

namespace PixLedger.Infrastructure.Persistence;

public sealed class TransferRepository : ITransferRepository
{
    private readonly PixLedgerDbContext _db;

    public TransferRepository(PixLedgerDbContext db) => _db = db;

    public Task AddAsync(PixTransfer transfer, CancellationToken cancellationToken = default) =>
        _db.Transfers.AddAsync(transfer, cancellationToken).AsTask();

    public Task<PixTransfer?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default) =>
        _db.Transfers.FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken);

    public Task<PixTransfer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Transfers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}
