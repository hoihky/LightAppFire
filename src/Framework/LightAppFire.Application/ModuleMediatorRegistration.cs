using System.Reflection;
using LightMediator;

namespace LightAppFire.Application;

/// <summary>
/// Helpers for registering LightMediator handlers scoped to a module.
/// </summary>
public static class ModuleMediatorRegistration
{
    /// <summary>
    /// Registers handlers from <paramref name="applicationAssembly"/> limited to the module namespace prefix.
    /// </summary>
    public static LightMediatorRegistration RegisterModuleHandlers(
        this LightMediatorRegistration registration,
        Assembly applicationAssembly,
        string moduleNamespacePrefix)
    {
        ArgumentNullException.ThrowIfNull(registration);
        ArgumentNullException.ThrowIfNull(applicationAssembly);
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleNamespacePrefix);

        return registration
            .Where(type => type.Namespace?.StartsWith(moduleNamespacePrefix, StringComparison.Ordinal) == true)
            .RegisterHandlersFromAssembly(applicationAssembly);
    }
}
