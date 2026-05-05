using System.Text.Json;
using JobSystem.Application.Dtos;
using JobSystem.Application.Interface.Persistence;
using JobSystem.Application.Interface.Repositories;
using JobSystem.Application.Interface.Service;
using JobSystem.Domain.Entities;
using JobSystem.Domain.Enum;

namespace JobSystem.Application.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _jobRepository;
    private readonly IOutboxRepository _outboxRepository;
    private readonly IUnitOfWork _unitOfWork;

    public JobService(
        IJobRepository jobRepository,
        IOutboxRepository outboxRepository,
        IUnitOfWork unitOfWork)
    {
        _jobRepository = jobRepository;
        _outboxRepository = outboxRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task CreateJob(CreateJobRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Type))
            throw new ArgumentException("Type is required");

        if (string.IsNullOrWhiteSpace(dto.Payload))
            throw new ArgumentException("Payload is required");

        var job = new Job
        {
            Id = Guid.NewGuid(),
            Type = dto.Type,
            Payload = dto.Payload,
            Status = StatusEnum.PENDING,
            CreatedAt = DateTime.UtcNow
        };

        var message = new JobMessage
        {
            Id = job.Id,
            Type = job.Type,
            Payload = job.Payload
        };

        var outbox = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Payload = JsonSerializer.Serialize(message),
            CreatedAt = DateTime.UtcNow,
            Processed = false
        };

        await _jobRepository.AddAsync(job);
        await _outboxRepository.AddAsync(outbox);
        await _unitOfWork.SaveChangesAsync();
    }
}
