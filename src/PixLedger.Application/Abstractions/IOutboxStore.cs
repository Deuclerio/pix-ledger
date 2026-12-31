using PixLedger.Domain.Entities;

namespace PixLedger.Application.Abstractions;

public interface IOutboxStore
{
    Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default);
}
