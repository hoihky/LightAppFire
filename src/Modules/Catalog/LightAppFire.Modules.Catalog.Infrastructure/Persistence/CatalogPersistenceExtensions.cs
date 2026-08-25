using LightAppFire.Infrastructure.EntityFrameworkCore;
using LightAppFire.Modules.Catalog.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LightAppFire.Modules.Catalog.Infrastructure.Persistence;

/// <summary>
/// Registers catalog EF Core persistence services.
/// </summary>
public static class CatalogPersistenceExtensions
{
    /// <summary>
    /// Adds catalog SQLite/relational persistence using EF Core.
    /// </summary>
    public static IServiceCollection AddCatalogPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString("Catalog")
            ?? "Data Source=catalog.db";

        services.AddLightAppFireDbContext<CatalogDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IProductRepository, EfProductRepository>();
        return services;
    }
}
