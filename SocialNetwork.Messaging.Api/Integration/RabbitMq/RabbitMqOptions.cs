namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public const string ConnectionStringName = "rabbitmq";

    public string ConnectionString { get; set; } = string.Empty;

    public string ClientName { get; set; } = "SocialNetwork.Messaging";

    public ushort PrefetchCount { get; set; } = 10;

    public int MaxDeliveryAttempts { get; set; } = 5;

    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(10);

    public TimeSpan ReconnectDelay { get; set; } = TimeSpan.FromSeconds(5);

    public TimeSpan ConnectionTimeout { get; set; } = TimeSpan.FromSeconds(5);

    public TimeSpan SessionValidationTimeout { get; set; } = TimeSpan.FromSeconds(5);

    public TimeSpan OutboxPollInterval { get; set; } = TimeSpan.FromSeconds(2);

    public int OutboxBatchSize { get; set; } = 50;

    public int OutboxMaxAttempts { get; set; } = 10;

    public bool HasValidConnectionString()
    {
        return Uri.TryCreate(ConnectionString, UriKind.Absolute, out var uri) && uri.Scheme is "amqp" or "amqps";
    }

    public bool HasValidLimits()
    {
        return PrefetchCount > 0
            && MaxDeliveryAttempts > 0
            && OutboxBatchSize > 0
            && OutboxMaxAttempts > 0
            && RetryDelay > TimeSpan.Zero
            && ReconnectDelay > TimeSpan.Zero
            && ConnectionTimeout > TimeSpan.Zero
            && SessionValidationTimeout > TimeSpan.Zero
            && OutboxPollInterval > TimeSpan.Zero;
    }
}
