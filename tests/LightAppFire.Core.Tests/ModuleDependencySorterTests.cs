using LightAppFire.Abstractions;
using LightAppFire.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LightAppFire.Core.Tests;

public sealed class ModuleDependencySorterTests
{
    [Fact]
    public void Sort_orders_dependent_modules_after_dependencies()
    {
        var services = new ServiceCollection();
        services.AddLightAppFire(new ConfigurationBuilder().Build(), builder =>
        {
            builder.AddModule(new TestModule("Catalog", ["Identity"]));
            builder.AddModule(new TestModule("Identity", []));
        });

        var registry = services.BuildServiceProvider().GetRequiredService<LightAppFireModuleRegistry>();

        Assert.Equal("Identity", registry.Modules[0].Name);
        Assert.Equal("Catalog", registry.Modules[1].Name);
    }

    [Fact]
    public void Sort_throws_when_dependency_is_missing()
    {
        var services = new ServiceCollection();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            services.AddLightAppFire(new ConfigurationBuilder().Build(), builder =>
                builder.AddModule(new TestModule("Catalog", ["Missing"]))));

        Assert.Contains("Missing", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Sort_throws_on_circular_dependencies()
    {
        var services = new ServiceCollection();

        Assert.Throws<InvalidOperationException>(() =>
            services.AddLightAppFire(new ConfigurationBuilder().Build(), builder =>
            {
                builder.AddModule(new TestModule("A", ["B"]));
                builder.AddModule(new TestModule("B", ["A"]));
            }));
    }

    private sealed class TestModule(string name, IReadOnlyList<string> dependsOn) : IAppModule
    {
        public string Name { get; } = name;
        public IReadOnlyList<string> DependsOn { get; } = dependsOn;

        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
        }

        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
        }
    }
}
