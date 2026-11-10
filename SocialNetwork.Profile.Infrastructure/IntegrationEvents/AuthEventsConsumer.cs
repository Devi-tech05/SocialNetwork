using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SocialNetwork.Auth.Contracts.Events;
using SocialNetwork.Auth.Contracts.Events.Lifecycle;
using SocialNetwork.Profile.Application.Abstractions.Services;

namespace SocialNetwork.Profile.Infrastructure.IntegrationEvents;

public sealed class AuthEventsConsumer(
    IConnection connection,
    IServiceScopeFactory scopeFactory,
    ILogger<AuthEventsConsumer> logger) : BackgroundService
{
    private const string DeadLetterExchange = "profile.dlx";
    private const string DeadLetterQueue = "profile.auth-events.dlq";
    private const string Queue = "profile.auth-events";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await DeclareTopologyAsync(channel, stoppingToken);
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 10, global: false, cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (_, ea) => OnReceivedAsync(channel, ea, stoppingToken);

        await channel.BasicConsumeAsync(Queue, autoAck: false, consumer, stoppingToken);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // გაჩერება
        }
    }

    private static async Task DeclareTopologyAsync(IChannel channel, CancellationToken ct)
    {
        await channel.ExchangeDeclareAsync(AuthEvents.Exchange, ExchangeType.Topic, durable: true, cancellationToken: ct);
        await channel.ExchangeDeclareAsync(DeadLetterExchange, ExchangeType.Fanout, durable: true, cancellationToken: ct);

        await channel.QueueDeclareAsync(DeadLetterQueue, durable: true, exclusive: false, autoDelete: false, cancellationToken: ct);
        await channel.QueueBindAsync(DeadLetterQueue, DeadLetterExchange, routingKey: string.Empty, cancellationToken: ct);

        await channel.QueueDeclareAsync(
            Queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?> { ["x-dead-letter-exchange"] = DeadLetterExchange },
            cancellationToken: ct);

        foreach (var key in new[] { AuthEvents.UserRegistered, AuthEvents.UserDeactivated, AuthEvents.UserActivated })
        {
            await channel.QueueBindAsync(Queue, AuthEvents.Exchange, key, cancellationToken: ct);
        }
    }

    private async Task OnReceivedAsync(IChannel channel, BasicDeliverEventArgs ea, CancellationToken ct)
    {
        try
        {
            if (!Guid.TryParse(ea.BasicProperties.MessageId, out var messageId))
            {
                throw new InvalidOperationException($"Invalid MessageId '{ea.BasicProperties.MessageId}'.");
            }

            await using var scope = scopeFactory.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<IUserEventsService>();

            switch (ea.RoutingKey)
            {
                case AuthEvents.UserRegistered:
                    await service.HandleUserRegisteredAsync(messageId, Deserialize<UserRegisteredEvent>(ea), ct);
                    break;
                case AuthEvents.UserDeactivated:
                    await service.HandleUserDeactivatedAsync(messageId, Deserialize<UserDeactivatedEvent>(ea), ct);
                    break;
                case AuthEvents.UserActivated:
                    await service.HandleUserActivatedAsync(messageId, Deserialize<UserActivatedEvent>(ea), ct);
                    break;
                default:
                    throw new InvalidOperationException($"Unknown routing key '{ea.RoutingKey}'.");
            }

            await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to process auth event {RoutingKey} (MessageId: {MessageId}); sending to DLQ.",
                ea.RoutingKey, ea.BasicProperties.MessageId);

            await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, ct);
        }
    }

    private static T Deserialize<T>(BasicDeliverEventArgs ea) =>
        JsonSerializer.Deserialize<T>(ea.Body.Span)
        ?? throw new JsonException($"Message body deserialized to null for {typeof(T).Name}.");
}
