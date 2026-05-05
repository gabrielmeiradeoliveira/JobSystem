using Google.Cloud.PubSub.V1;
using JobSystem.Application.Interface.Messaging;
using Google.Protobuf;

namespace JobSystem.Infrastructure.Messaging;

public class PubSubPublisher : IJobPublisher
{
    private readonly PublisherClient _client;

    public PubSubPublisher(PublisherClient client)
    {
        _client = client;
    }

    public async Task PublishAsync(string message)
    {
        var data = ByteString.CopyFromUtf8(message);

        var messageToPublish = new PubsubMessage { Data = data };

        await _client.PublishAsync(messageToPublish);
    }
}