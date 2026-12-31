using PixLedger.Domain.Entities;

namespace PixLedger.Application.Abstractions;

public interface IPixKeyRepository
{
    Task AddAsync(PixKey pixKey, CancellationToken cancellationToken = default);
    Task<PixKey?> GetByValueAsync(string value, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PixKey>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
}
