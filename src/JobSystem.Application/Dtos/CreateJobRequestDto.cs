namespace JobSystem.Application.Dtos;

public class CreateJobRequestDto
{
    public string Type { get; set; } = "";
    public string Payload { get; set; } = "";
}