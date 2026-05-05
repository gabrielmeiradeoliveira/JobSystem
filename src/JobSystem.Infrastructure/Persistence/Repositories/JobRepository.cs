using JobSystem.Application.Interface.Repositories;
using JobSystem.Domain.Entities;

namespace JobSystem.Infrastructure.Persistence.Repository;

public class JobRepository : IJobRepository
{
    private readonly AppDbContext _db;

    public JobRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Job job)
    {
        await _db.Jobs.AddAsync(job);
    }
}
