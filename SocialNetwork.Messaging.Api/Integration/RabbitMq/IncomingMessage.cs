namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed record IncomingMessage(
    string RoutingKey,
    string? MessageId,
    string? CorrelationId,
    ReadOnlyMemory<byte> Body,
    int DeliveryAttempt);
