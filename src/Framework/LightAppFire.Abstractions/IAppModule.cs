namespace LightAppFire.Abstractions;

/// <summary>
/// A plug-in module that registers services and endpoints into the host application.
/// </summary>
public interface IAppModule
{
    /// <summary>Unique module name used for dependency ordering.</summary>
    string Name { get; }

    /// <summary>Names of modules that must be registered before this one.</summary>
    IReadOnlyList<string> DependsOn { get; }

    /// <summary>Registers module services into the application container.</summary>
    void ConfigureServices(IServiceCollection services, IConfiguration configuration);

    /// <summary>Maps HTTP endpoints exposed by the module.</summary>
    void MapEndpoints(IEndpointRouteBuilder endpoints);
}
