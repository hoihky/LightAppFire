using LightAppFire.Abstractions;

namespace LightAppFire.Hosting;

/// <summary>
/// Maps endpoints for all registered LightAppFire modules.
/// </summary>
public static class LightAppFireEndpointExtensions
{
    /// <summary>
    /// Invokes <see cref="IAppModule.MapEndpoints"/> for each registered module.
    /// </summary>
    public static WebApplication MapLightAppFireModules(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        var registry = app.Services.GetRequiredService<LightAppFireModuleRegistry>();
        foreach (var module in registry.Modules)
            module.MapEndpoints(app);

        return app;
    }
}
