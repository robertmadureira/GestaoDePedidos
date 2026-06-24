using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Repositories;

public interface IOutboxRepository
{
    Task AddAsync(OutboxMessage message, CancellationToken ct);
    Task<List<OutboxMessage>> GetPendingAsync(int batchSize, CancellationToken ct);
    Task MarkAsSentAsync(Guid id, CancellationToken ct);
}
