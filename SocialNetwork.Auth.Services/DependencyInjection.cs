using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SocialNetwork.Auth.Entities.Interfaces;
using SocialNetwork.Auth.Services.Interfaces;
using SocialNetwork.Auth.Services.Security;

namespace SocialNetwork.Auth.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthServices(this IServiceCollection services)
    {
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
