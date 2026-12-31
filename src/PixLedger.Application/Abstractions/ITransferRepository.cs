using PixLedger.Domain.Entities;

namespace PixLedger.Application.Abstractions;

public interface ITransferRepository
{
    Task AddAsync(PixTransfer transfer, CancellationToken cancellationToken = default);
    Task<PixTransfer?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);
    Task<PixTransfer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
