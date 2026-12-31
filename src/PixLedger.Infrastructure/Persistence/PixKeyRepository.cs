using Microsoft.EntityFrameworkCore;
using PixLedger.Application.Abstractions;
using PixLedger.Domain.Entities;

namespace PixLedger.Infrastructure.Persistence;

public sealed class PixKeyRepository : IPixKeyRepository
{
    private readonly PixLedgerDbContext _db;

    public PixKeyRepository(PixLedgerDbContext db) => _db = db;

    public Task AddAsync(PixKey pixKey, CancellationToken cancellationToken = default) =>
        _db.PixKeys.AddAsync(pixKey, cancellationToken).AsTask();

    public Task<PixKey?> GetByValueAsync(string value, CancellationToken cancellationToken = default) =>
        _db.PixKeys.FirstOrDefaultAsync(x => x.Value == value, cancellationToken);

    public async Task<IReadOnlyList<PixKey>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default) =>
        await _db.PixKeys.Where(x => x.AccountId == accountId).ToListAsync(cancellationToken);
}
