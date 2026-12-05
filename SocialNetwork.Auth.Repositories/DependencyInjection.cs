using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SocialNetwork.Auth.Entities.Interfaces;
using SocialNetwork.Auth.Repositories.Database;

namespace SocialNetwork.Auth.Repositories;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthRepositories(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AuthDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPendingRegistrationRepository, PendingRegistrationRepository>();

        return services;
    }
}
