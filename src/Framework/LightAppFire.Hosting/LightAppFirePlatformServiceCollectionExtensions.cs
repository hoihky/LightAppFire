using LightAppFire.Abstractions;
using LightAppFire.Abstractions.Configuration;
using LightAppFire.Abstractions.Idempotency;
using LightAppFire.Hosting.Cors;
using LightAppFire.Hosting.Health;
using LightAppFire.Hosting.Idempotency;
using LightAppFire.Hosting.RateLimiting;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace LightAppFire.Hosting;

/// <summary>
/// Registers platform services such as CORS, rate limiting, and idempotency.
/// </summary>
internal static class LightAppFirePlatformServiceCollectionExtensions
{
    public static IServiceCollection AddLightAppFirePlatform(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<LightAppFireOptions>()
            .Bind(configuration.GetSection(LightAppFireOptions.SectionName))
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<LightAppFireOptions>, Configuration.LightAppFireOptionsValidator>();

        services.TryAddSingleton<IIdempotencyStore, MemoryIdempotencyStore>();

        var optionsSnapshot = configuration
            .GetSection(LightAppFireOptions.SectionName)
            .Get<LightAppFireOptions>() ?? new LightAppFireOptions();

        var optionsWrapper = Options.Create(optionsSnapshot);

        services.AddLightAppFireCors(optionsWrapper);
        services.AddLightAppFireRateLimiting(optionsWrapper);

        return services;
    }

    public static void ConfigureModuleHealthChecks(
        this IServiceCollection services,
        IReadOnlyList<IAppModule> modules)
    {
        var healthChecksBuilder = services.AddHealthChecks();

        foreach (var module in modules)
        {
            if (module is IHealthCheckContributor contributor)
                contributor.ConfigureHealthChecks(healthChecksBuilder);
        }
    }
}
