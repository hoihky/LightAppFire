using LightAppFire.Abstractions;
using LightAppFire.Abstractions.Configuration;
using LightAppFire.Application;
using LightAppFire.Hosting.Cors;
using LightAppFire.Hosting.Health;
using LightAppFire.Hosting.Idempotency;
using LightAppFire.Hosting.RateLimiting;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LightAppFire.Hosting;

/// <summary>
/// Dependency injection extensions for LightAppFire host composition.
/// </summary>
public static class LightAppFireServiceCollectionExtensions
{
    /// <summary>
    /// Registers LightAppFire modules and shared services.
    /// </summary>
    public static LightAppFireBuilder AddLightAppFire(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<LightAppFireBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddLightAppFireApplication();
        services.AddLightAppFirePlatform(configuration);
        services.AddProblemDetails();
        services.AddExceptionHandler<LightAppFireExceptionHandler>();

        var builder = new LightAppFireBuilder(services, configuration);
        configure?.Invoke(builder);

        var modules = builder.BuildModules();
        services.ConfigureModuleHealthChecks(modules);
        services.TryAddSingleton(new LightAppFireModuleRegistry(modules));

        return builder;
    }
}
