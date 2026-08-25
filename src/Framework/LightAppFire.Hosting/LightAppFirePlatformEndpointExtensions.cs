using LightAppFire.Abstractions.Configuration;
using LightAppFire.Hosting.Cors;
using LightAppFire.Hosting.Health;
using LightAppFire.Hosting.Idempotency;
using LightAppFire.Hosting.RateLimiting;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace LightAppFire.Hosting;

/// <summary>
/// Maps platform endpoints such as health checks and diagnostics.
/// </summary>
public static class LightAppFirePlatformEndpointExtensions
{
    /// <summary>Maps <c>/health</c> and <c>/health/ready</c> endpoints.</summary>
    public static WebApplication MapLightAppFireHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health");
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
        });

        return app;
    }

    /// <summary>Maps a development-only diagnostics endpoint.</summary>
    public static WebApplication MapLightAppFireDiagnostics(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return app;

        app.MapGet("/diagnostics", (LightAppFireModuleRegistry registry, IOptions<LightAppFireOptions> options) =>
            {
                var payload = new
                {
                    framework = "LightAppFire",
                    environment = app.Environment.EnvironmentName,
                    apiVersion = options.Value.ApiVersioning.DefaultVersion,
                    modules = registry.Modules.Select(module => module.Name).ToArray(),
                };

                return Results.Ok(payload);
            })
            .WithName("LightAppFireDiagnostics")
            .ExcludeFromDescription();

        return app;
    }
}
