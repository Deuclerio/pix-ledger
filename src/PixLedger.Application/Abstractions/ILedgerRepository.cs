using PixLedger.Domain.Entities;

namespace PixLedger.Application.Abstractions;

public interface ILedgerRepository
{
    Task AddRangeAsync(IEnumerable<LedgerEntry> entries, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LedgerEntry>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
}
