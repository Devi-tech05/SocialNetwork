using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SocialNetwork.EventBus;
using SocialNetwork.Profile.Infrastructure.Persistence;
using SocialNetwork.Profile.Application.Abstractions.Persistence;
using SocialNetwork.Profile.Infrastructure.RabbitMq;

namespace SocialNetwork.Profile.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddProfileInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ProfileDbContext>(options => options.UseSqlServer(connectionString));

        // რეპოზიტორებს UnitOfWork თავად ქმნის (Lazy), ამიტომ მხოლოდ ის რეგისტრირდება.
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddConsumer<AuthEventsConsumer>();

        return services;
    }
}
