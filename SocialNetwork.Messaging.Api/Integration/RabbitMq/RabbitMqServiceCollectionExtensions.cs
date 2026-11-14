using SocialNetwork.Messaging.Api.Authentication;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public static class RabbitMqServiceCollectionExtensions
{
    public static IServiceCollection AddMessagingRabbitMq(this IServiceCollection services, IConfiguration configuration)
    {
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

        services.AddSingleton<RabbitMqConnectionProvider>();

        services.AddSingleton<RabbitMqAccessTokenValidator>();
        services.AddSingleton<IAccessTokenValidator>(provider => provider.GetRequiredService<RabbitMqAccessTokenValidator>());

        services.AddScoped<FriendshipEventHandler>();
        services.AddScoped<AuthLifecycleEventHandler>();

        services.AddHostedService<FriendshipEventsConsumer>();
        services.AddHostedService<AuthLifecycleEventsConsumer>();
        services.AddHostedService<OutboxPublisher>();

        return services;
    }
}
