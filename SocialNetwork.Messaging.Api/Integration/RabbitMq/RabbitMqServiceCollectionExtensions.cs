using SocialNetwork.EventBus;
using SocialNetwork.EventBus.Outbox;
using SocialNetwork.Messaging.Api.Authentication;
using SocialNetwork.Messaging.Api.Integration.RabbitMq.Consumers;
using SocialNetwork.Messaging.Api.Integration.RabbitMq.Outbox;
using SocialNetwork.Messaging.Api.Integration.RabbitMq.SessionValidation;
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

        services.Configure<OutboxOptions>(configuration.GetSection($"{RabbitMqOptions.SectionName}:Outbox"));

        services.AddSingleton<AuditRetentionQueue>();

        services.AddSingleton<RabbitMqAccessTokenValidator>();
        services.AddSingleton<IAccessTokenValidator>(provider => provider.GetRequiredService<RabbitMqAccessTokenValidator>());

        services.AddConsumer<FriendshipEventsConsumer>();
        services.AddConsumer<AuthLifecycleEventsConsumer>();
        services.AddOutboxPublisher<OutboxStore>(MessagingEvents.Exchange);

        return builder;
    }
}
