using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace SocialNetwork.Localization
{
    public static class LocalizationExtensions
    {
        public static IServiceCollection AddSocialNetworkLocalization(this IServiceCollection services)
       => services.AddLocalization();

        public static IApplicationBuilder UseSocialNetworkLocalization(this IApplicationBuilder app)
        => app.UseRequestLocalization(new RequestLocalizationOptions()
            .SetDefaultCulture(SupportedLanguages.Default)
            .AddSupportedCultures(SupportedLanguages.All)
            .AddSupportedUICultures(SupportedLanguages.All));
    }
}
