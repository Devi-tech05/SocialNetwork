namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed record ConsumerDefinition(string Exchange, string Queue, IReadOnlyList<string> RoutingKeys)
{
    public string RetryQueue => $"{Queue}.retry";

    public string DeadLetterQueue => $"{Queue}.dlq";
}
