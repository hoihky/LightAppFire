using LightAppFire.Abstractions.Configuration;
using Microsoft.Extensions.Options;

namespace LightAppFire.Hosting.Cors;

/// <summary>
/// Registers CORS from LightAppFire configuration.
/// </summary>
internal static class LightAppFireCorsExtensions
{
    public static IServiceCollection AddLightAppFireCors(
        this IServiceCollection services,
        IOptions<LightAppFireOptions> options)
    {
        if (!options.Value.Cors.Enabled)
            return services;

        var corsOptions = options.Value.Cors;

        services.AddCors(cors =>
        {
            cors.AddPolicy(LightAppFireCorsPolicy.Name, policy =>
            {
                policy.WithOrigins(corsOptions.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return services;
    }
}
