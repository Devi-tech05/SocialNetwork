using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SocialNetwork.Profile.Application.Abstractions.Services;
using SocialNetwork.Profile.Application.Implementations;

namespace SocialNetwork.Profile.Application
{
    public static class DependencyInjection
    {
        // სერვისები internal-ია, ამიტომ რეგისტრაცია აქ ხდება და Api მხოლოდ ინტერფეისებს ხედავს.
        public static IServiceCollection AddProfileApplication(this IServiceCollection services)
        {
            services.TryAddSingleton(TimeProvider.System);

            services.AddScoped<IProfileService, ProfileService>();
            services.AddScoped<IProfileSearchService, ProfileSearchService>();
            services.AddScoped<IUserEventsService, UserEventsService>();
            services.AddScoped<IAdminProfileService, AdminProfileService>();

            return services;
        }
    }
}
