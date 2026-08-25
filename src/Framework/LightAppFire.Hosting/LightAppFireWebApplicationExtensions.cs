using LightAppFire.Abstractions.Configuration;
using LightAppFire.Hosting.Cors;
using LightAppFire.Hosting.Idempotency;
using LightAppFire.Hosting.RateLimiting;
using Microsoft.Extensions.Options;

namespace LightAppFire.Hosting;

/// <summary>
/// ASP.NET Core pipeline extensions for LightAppFire hosts.
/// </summary>
public static class LightAppFireWebApplicationExtensions
{
    /// <summary>
    /// Adds correlation tracking, exception handling, and problem details support.
    /// </summary>
    public static WebApplication UseLightAppFire(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        var options = app.Services.GetRequiredService<IOptions<LightAppFireOptions>>().Value;

        app.UseMiddleware<CorrelationIdMiddleware>();

        if (options.Cors.Enabled)
            app.UseCors(LightAppFireCorsPolicy.Name);

        if (options.RateLimiting.Enabled)
            app.UseRateLimiter();

        if (options.Idempotency.Enabled)
            app.UseMiddleware<IdempotencyMiddleware>();

        app.UseExceptionHandler();
        return app;
    }
}
