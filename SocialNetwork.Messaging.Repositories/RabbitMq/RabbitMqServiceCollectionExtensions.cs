using SocialNetwork.EventBus;
using SocialNetwork.EventBus.Outbox;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SocialNetwork.Messaging.Services.Abstractions.Integration;
using SocialNetwork.Messaging.Repositories.RabbitMq.Consumers;
using SocialNetwork.Messaging.Repositories.RabbitMq.Outbox;
using SocialNetwork.Messaging.Repositories.RabbitMq.SessionValidation;
using SocialNetwork.Messaging.Contracts.Events;

namespace SocialNetwork.Messaging.Repositories.RabbitMq;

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

        services.AddConsumer<SocialGraphEventsConsumer>();
        services.AddConsumer<AuthEventsConsumer>();
        services.AddOutboxPublisher<OutboxStore>(MessagingEvents.Exchange);

        return builder;
    }
}
