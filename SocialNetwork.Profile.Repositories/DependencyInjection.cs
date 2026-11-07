using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SocialNetwork.Profile.Repositories.Database;
using SocialNetwork.Profile.Services.Abstractions.Persistence;

namespace SocialNetwork.Profile.Repositories;

public static class DependencyInjection
{
    public static IServiceCollection AddProfilePersistence(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ProfileDbContext>(options => options.UseSqlServer(connectionString));

        // რეპოზიტორებს UnitOfWork თავად ქმნის (Lazy), ამიტომ მხოლოდ ის რეგისტრირდება.
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
