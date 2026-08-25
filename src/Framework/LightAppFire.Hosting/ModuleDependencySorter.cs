using LightAppFire.Abstractions;

namespace LightAppFire.Hosting;

/// <summary>
/// Orders modules by declared dependencies using topological sort.
/// </summary>
internal static class ModuleDependencySorter
{
    internal static IReadOnlyList<IAppModule> Sort(IReadOnlyList<IAppModule> modules)
    {
        if (modules.Count == 0)
            return modules;

        var byName = modules.ToDictionary(module => module.Name, StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var visiting = new HashSet<string>(StringComparer.Ordinal);
        var ordered = new List<IAppModule>(modules.Count);

        foreach (var module in modules)
            Visit(module, byName, visited, visiting, ordered);

        return ordered;
    }

    private static void Visit(
        IAppModule module,
        IReadOnlyDictionary<string, IAppModule> byName,
        ISet<string> visited,
        ISet<string> visiting,
        IList<IAppModule> ordered)
    {
        if (visited.Contains(module.Name))
            return;

        if (!visiting.Add(module.Name))
        {
            throw new InvalidOperationException(
                $"Circular module dependency detected involving '{module.Name}'.");
        }

        foreach (var dependencyName in module.DependsOn)
        {
            if (!byName.TryGetValue(dependencyName, out var dependency))
            {
                throw new InvalidOperationException(
                    $"Module '{module.Name}' depends on '{dependencyName}', which is not registered.");
            }

            Visit(dependency, byName, visited, visiting, ordered);
        }

        visiting.Remove(module.Name);
        visited.Add(module.Name);
        ordered.Add(module);
    }
}
