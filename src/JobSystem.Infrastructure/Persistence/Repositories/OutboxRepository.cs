using JobSystem.Application.Interface.Repositories;
using JobSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobSystem.Infrastructure.Persistence.Repository;

public class OutboxRepository : IOutboxRepository
{
    private readonly AppDbContext _db;

    public OutboxRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(OutboxMessage message)
    {
        await _db.OutboxMessages.AddAsync(message);
    }

    public async Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(
        int take,
        CancellationToken cancellationToken = default)
    {
        return await _db.OutboxMessages
            .Where(message => !message.Processed)
            .OrderBy(message => message.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task MarkAsProcessedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var message = await _db.OutboxMessages.FindAsync([id], cancellationToken);

        if (message is null)
            return;

        message.Processed = true;
    }
}
