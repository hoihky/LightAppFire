using LightAppFire.Abstractions;
using LightAppFire.Application.DomainEvents;
using LightAppFire.Core.Domain;
using LightAppFire.Infrastructure.EntityFrameworkCore.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LightAppFire.Infrastructure.EntityFrameworkCore;

/// <summary>
/// Dependency injection helpers for LightAppFire EF Core persistence.
/// </summary>
public static class LightAppFireEntityFrameworkCoreExtensions
{
    /// <summary>
    /// Registers a <see cref="BaseDbContext"/> derivative with auditing, soft delete, and outbox support.
    /// </summary>
    public static IServiceCollection AddLightAppFireDbContext<TContext>(
        this IServiceCollection services,
        Action<DbContextOptionsBuilder>? configureProvider = null)
        where TContext : BaseDbContext
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddScoped<AuditSaveChangesInterceptor>();

        services.AddDbContext<TContext>((serviceProvider, options) =>
        {
            options.AddInterceptors(serviceProvider.GetRequiredService<AuditSaveChangesInterceptor>());
            configureProvider?.Invoke(options);
        });

        services.TryAddScoped(typeof(EfUnitOfWork<>));
        services.TryAddScoped<IUnitOfWork>(sp =>
        {
            var context = sp.GetRequiredService<TContext>();
            return ActivatorUtilities.CreateInstance<EfUnitOfWork<TContext>>(sp, context);
        });

        services.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, OutboxDispatcherHostedService>());

        return services;
    }
}
