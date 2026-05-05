namespace JobSystem.Domain.Entities;

public class JobMessage
{
    public Guid Id { get; set; }
    public string Type { get; set; }
    public string Payload { get; set; }
}