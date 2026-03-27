using FinBeat.Notify.Events;
using Wolverine;

namespace FinBeat.Notify.Presentation.Api.Controllers;

public sealed class TeamsEmailEventPublisher : ITeamsEmailEventPublisher
{
    private const string KafkaConnectionString = "KafkaMessaging";
    private const string RabbitMqConnectionString = "RabbitMqMessaging";

    private readonly IMessageBus _bus;
    private readonly IConfiguration _configuration;

    public TeamsEmailEventPublisher(IMessageBus bus, IConfiguration configuration)
    {
        _bus = bus;
        _configuration = configuration;
    }

    public async Task PublishAsync(EmailMessageEvent evt, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var endpoint = _bus.EndpointFor(GetTeamsEmailDestination());
        await endpoint.SendAsync(evt);
    }

    private Uri GetTeamsEmailDestination()
    {
        if (!string.IsNullOrEmpty(_configuration.GetConnectionString(KafkaConnectionString)))
        {
            return new Uri($"kafka://{EventTopics.TeamsEmailMessageTopic}");
        }

        if (!string.IsNullOrEmpty(_configuration.GetConnectionString(RabbitMqConnectionString)))
        {
            return new Uri($"rabbitmq://queue/{EventTopics.TeamsEmailMessageTopic}");
        }

        throw new InvalidOperationException("No messaging connection string configured for Kafka or RabbitMQ.");
    }
}
