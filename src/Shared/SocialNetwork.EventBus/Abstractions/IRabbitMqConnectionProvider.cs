using RabbitMQ.Client;

namespace SocialNetwork.EventBus.Abstractions;

public interface IRabbitMqConnectionProvider
{
    Task<IConnection> GetConnectionAsync(CancellationToken ct);
}