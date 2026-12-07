using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SocialNetwork.Messaging.Repositories.Data;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;

namespace SocialNetwork.Messaging.Repositories;

public static class DependencyInjection
{
    public static IServiceCollection AddMessagingPersistence(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<MessagingDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
