namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public interface IIntegrationMessageHandler
{
    Task HandleAsync(IncomingMessage message, CancellationToken cancellationToken);
}
