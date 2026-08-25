using LightAppFire.Abstractions;

namespace LightAppFire.Hosting;

/// <summary>
/// Holds registered modules for endpoint mapping at application startup.
/// </summary>
public sealed class LightAppFireModuleRegistry
{
    internal LightAppFireModuleRegistry(IReadOnlyList<IAppModule> modules) =>
        Modules = modules ?? throw new ArgumentNullException(nameof(modules));

    /// <summary>Modules in dependency order.</summary>
    public IReadOnlyList<IAppModule> Modules { get; }
}
