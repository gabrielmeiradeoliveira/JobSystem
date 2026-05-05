namespace JobSystem.Application.Interface.Messaging;

public interface IJobPublisher
{
    Task PublishAsync(string message);
}