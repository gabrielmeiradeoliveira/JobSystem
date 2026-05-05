using JobSystem.Domain.Entities;

namespace JobSystem.Application.Interface.Repositories;

public interface IJobRepository
{
    Task AddAsync(Job job);
}