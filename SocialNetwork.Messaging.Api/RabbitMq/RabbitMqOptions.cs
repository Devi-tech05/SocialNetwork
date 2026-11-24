namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public const string ConnectionStringName = "rabbitmq";

    public string ClientName { get; set; } = "SocialNetwork.Messaging";

    public ushort PrefetchCount { get; set; } = 10;

    public int MaxDeliveryAttempts { get; set; } = 5;

    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(10);

    public TimeSpan ConnectionTimeout { get; set; } = TimeSpan.FromSeconds(5);

    public TimeSpan SessionValidationTimeout { get; set; } = TimeSpan.FromSeconds(5);

    public int OutboxMaxAttempts { get; set; } = 10;

    public bool HasValidLimits()
    {
        return PrefetchCount > 0
            && MaxDeliveryAttempts > 0
            && OutboxMaxAttempts > 0
            && RetryDelay > TimeSpan.Zero
            && ConnectionTimeout > TimeSpan.Zero
            && SessionValidationTimeout > TimeSpan.Zero;
    }
}
