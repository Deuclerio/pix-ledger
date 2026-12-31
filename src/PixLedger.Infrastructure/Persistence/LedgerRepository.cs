using Microsoft.EntityFrameworkCore;
using PixLedger.Application.Abstractions;
using PixLedger.Domain.Entities;

namespace PixLedger.Infrastructure.Persistence;

public sealed class LedgerRepository : ILedgerRepository
{
    private readonly PixLedgerDbContext _db;

    public LedgerRepository(PixLedgerDbContext db) => _db = db;

    public Task AddRangeAsync(IEnumerable<LedgerEntry> entries, CancellationToken cancellationToken = default) =>
        _db.LedgerEntries.AddRangeAsync(entries, cancellationToken);

    public async Task<IReadOnlyList<LedgerEntry>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default) =>
        await _db.LedgerEntries
            .Where(x => x.AccountId == accountId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
}
