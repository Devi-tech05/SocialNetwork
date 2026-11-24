using Microsoft.Extensions.Options;
using SocialNetwork.EventBus;
using SocialNetwork.EventBus.Outbox;
using SocialNetwork.Messaging.Api.Authentication;
using SocialNetwork.Messaging.Contracts.Events;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public static class RabbitMqServiceCollectionExtensions
{
    public static IHostApplicationBuilder AddMessagingRabbitMq(this IHostApplicationBuilder builder)
    {
        var configuration = builder.Configuration;
        var services = builder.Services;

        services.AddOptions<RabbitMqOptions>()
            .Bind(configuration.GetSection(RabbitMqOptions.SectionName))
            .Configure(options =>
            {
                var connectionString = configuration.GetConnectionString(RabbitMqOptions.ConnectionStringName);
                if (!string.IsNullOrWhiteSpace(connectionString))
                {
                    options.ConnectionString = connectionString;
                }
            })
            .Validate(options => options.HasValidConnectionString(),
                $"Configure an amqp:// or amqps:// URI in 'ConnectionStrings:{RabbitMqOptions.ConnectionStringName}'.")
            .Validate(options => options.HasValidLimits(),
                $"The '{RabbitMqOptions.SectionName}' settings must use positive limits and durations.")
            .ValidateOnStart();

        // The shared EventBus opens its connection from the IConnectionFactory registered here.
        var settings = configuration.GetSection(RabbitMqOptions.SectionName).Get<RabbitMqOptions>() ?? new RabbitMqOptions();
        builder.AddRabbitMQClient(RabbitMqOptions.ConnectionStringName, configureConnectionFactory: factory =>
        {
            factory.ClientProvidedName = settings.ClientName;
            factory.RequestedConnectionTimeout = settings.ConnectionTimeout;
        });

        services.AddOptions<OutboxOptions>()
            .Configure<IOptions<RabbitMqOptions>>((outbox, rabbitMq) =>
            {
                outbox.PollInterval = rabbitMq.Value.OutboxPollInterval;
                outbox.BatchSize = rabbitMq.Value.OutboxBatchSize;
            });

        services.AddSingleton<AuditRetentionQueue>();

        services.AddSingleton<RabbitMqAccessTokenValidator>();
        services.AddSingleton<IAccessTokenValidator>(provider => provider.GetRequiredService<RabbitMqAccessTokenValidator>());

        services.AddScoped<FriendshipEventHandler>();
        services.AddScoped<AuthLifecycleEventHandler>();

        services.AddConsumer<FriendshipEventsConsumer>();
        services.AddConsumer<AuthLifecycleEventsConsumer>();
        services.AddOutboxPublisher<OutboxStore>(MessagingEvents.Exchange);

        return builder;
    }
}
