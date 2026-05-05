using System.Text.Json;
using JobSystem.Application.Dtos;
using JobSystem.Application.Interface.Persistence;
using JobSystem.Application.Interface.Repositories;
using JobSystem.Application.Services;
using JobSystem.Domain.Entities;
using JobSystem.Domain.Enum;
using Xunit;

namespace JobSystem.Application.Tests;

public class JobServiceTests
{
    [Fact]
    public async Task CreateJob_CreatesJobAndOutboxMessageInSameUnitOfWork()
    {
        var jobRepository = new InMemoryJobRepository();
        var outboxRepository = new InMemoryOutboxRepository();
        var unitOfWork = new SpyUnitOfWork();
        var service = new JobService(jobRepository, outboxRepository, unitOfWork);

        await service.CreateJob(new CreateJobRequestDto
        {
            Type = "email",
            Payload = "{\"to\":\"user@example.com\"}"
        });

        var job = Assert.Single(jobRepository.Jobs);
        Assert.Equal("email", job.Type);
        Assert.Equal(StatusEnum.PENDING, job.Status);

        var outboxMessage = Assert.Single(outboxRepository.Messages);
        Assert.False(outboxMessage.Processed);

        var message = JsonSerializer.Deserialize<JobMessage>(outboxMessage.Payload);
        Assert.NotNull(message);
        Assert.Equal(job.Id, message.Id);
        Assert.Equal(job.Type, message.Type);
        Assert.Equal(job.Payload, message.Payload);

        Assert.Equal(1, unitOfWork.SaveChangesCalls);
    }

    [Theory]
    [InlineData("", "{\"payload\":true}")]
    [InlineData("email", "")]
    public async Task CreateJob_WithInvalidInput_DoesNotSave(string type, string payload)
    {
        var jobRepository = new InMemoryJobRepository();
        var outboxRepository = new InMemoryOutboxRepository();
        var unitOfWork = new SpyUnitOfWork();
        var service = new JobService(jobRepository, outboxRepository, unitOfWork);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateJob(new CreateJobRequestDto
            {
                Type = type,
                Payload = payload
            }));

        Assert.Empty(jobRepository.Jobs);
        Assert.Empty(outboxRepository.Messages);
        Assert.Equal(0, unitOfWork.SaveChangesCalls);
    }

    private sealed class InMemoryJobRepository : IJobRepository
    {
        public List<Job> Jobs { get; } = [];

        public Task AddAsync(Job job)
        {
            Jobs.Add(job);
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryOutboxRepository : IOutboxRepository
    {
        public List<OutboxMessage> Messages { get; } = [];

        public Task AddAsync(OutboxMessage message)
        {
            Messages.Add(message);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(
            int take,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<OutboxMessage> messages = Messages
                .Where(message => !message.Processed)
                .Take(take)
                .ToList();

            return Task.FromResult(messages);
        }

        public Task MarkAsProcessedAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var message = Messages.FirstOrDefault(message => message.Id == id);

            if (message is not null)
                message.Processed = true;

            return Task.CompletedTask;
        }
    }

    private sealed class SpyUnitOfWork : IUnitOfWork
    {
        public int SaveChangesCalls { get; private set; }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCalls++;
            return Task.CompletedTask;
        }
    }
}
