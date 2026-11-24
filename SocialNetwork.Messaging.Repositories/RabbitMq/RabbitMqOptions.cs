namespace SocialNetwork.Messaging.Repositories.RabbitMq;

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public const string ConnectionStringName = "rabbitmq";

    public string ClientName { get; set; } = "SocialNetwork.Messaging";

    public TimeSpan ConnectionTimeout { get; set; } = TimeSpan.FromSeconds(5);

    public TimeSpan SessionValidationTimeout { get; set; } = TimeSpan.FromSeconds(5);

    public int OutboxMaxAttempts { get; set; } = 10;

    public bool HasValidLimits()
    {
        return OutboxMaxAttempts > 0
            && ConnectionTimeout > TimeSpan.Zero
            && SessionValidationTimeout > TimeSpan.Zero;
    }
}
