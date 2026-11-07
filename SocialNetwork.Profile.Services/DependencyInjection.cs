using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SocialNetwork.Profile.Services.Profiles;

namespace SocialNetwork.Profile.Services
{
    public static class DependencyInjection
    {
        // სერვისები internal-ია, ამიტომ რეგისტრაცია აქ ხდება და Api მხოლოდ ინტერფეისებს ხედავს.
        public static IServiceCollection AddProfileServices(this IServiceCollection services)
        {
            services.TryAddSingleton(TimeProvider.System);

            services.AddScoped<IProfileService, ProfileService>();
            services.AddScoped<IProfileSearchService, ProfileSearchService>();

            return services;
        }
    }
}
