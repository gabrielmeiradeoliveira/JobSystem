using JobSystem.Application.Dtos;
using JobSystem.Domain.Entities;

namespace JobSystem.Application.Interface.Service;

public interface IJobService
{
    Task CreateJob(CreateJobRequestDto dto);
}