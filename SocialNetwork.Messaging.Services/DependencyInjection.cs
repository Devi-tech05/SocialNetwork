using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SocialNetwork.Messaging.Services.Abstractions.Services;
using SocialNetwork.Messaging.Services.Implementations;

namespace SocialNetwork.Messaging.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddMessagingServices(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IFriendshipReplicaUpdater, FriendshipReplicaService>();

        return services;
    }
}
