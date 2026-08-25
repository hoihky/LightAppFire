using LightAppFire.Abstractions;

namespace LightAppFire.Hosting;

/// <summary>
/// Fluent builder for registering LightAppFire modules and services.
/// </summary>
public sealed class LightAppFireBuilder
{
    private readonly List<IAppModule> _modules = [];

    internal LightAppFireBuilder(IServiceCollection services, IConfiguration configuration)
    {
        Services = services ?? throw new ArgumentNullException(nameof(services));
        Configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    /// <summary>Application service collection.</summary>
    public IServiceCollection Services { get; }

    /// <summary>Application configuration.</summary>
    public IConfiguration Configuration { get; }

    /// <summary>Registers a module instance.</summary>
    public LightAppFireBuilder AddModule(IAppModule module)
    {
        ArgumentNullException.ThrowIfNull(module);
        _modules.Add(module);
        return this;
    }

    /// <summary>Registers a module by type.</summary>
    public LightAppFireBuilder AddModule<TModule>()
        where TModule : IAppModule, new()
    {
        _modules.Add(new TModule());
        return this;
    }

    internal IReadOnlyList<IAppModule> BuildModules()
    {
        var ordered = ModuleDependencySorter.Sort(_modules);
        foreach (var module in ordered)
            module.ConfigureServices(Services, Configuration);

        return ordered;
    }
}
