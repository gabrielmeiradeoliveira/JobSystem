using JobSystem.Domain.Enum;

namespace JobSystem.Domain.Entities;

public class Job
{
    public Guid Id { get; set; }
    public string Type { get; set; } = "";
    public string Payload { get; set; } = "";
    public StatusEnum Status { get; set; } = StatusEnum.PENDING;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}