using JobSystem.Domain.Entities;

namespace JobSystem.Application.Interface.Repositories;

public interface IOutboxRepository
{
    Task AddAsync(OutboxMessage message);
    Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(int take, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(Guid id, CancellationToken cancellationToken = default);
}
