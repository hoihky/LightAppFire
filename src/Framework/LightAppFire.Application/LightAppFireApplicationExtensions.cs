using LightAppFire.Application.Caching;
using LightAppFire.Abstractions;
using LightAppFire.Abstractions.Caching;
using LightAppFire.Application.DomainEvents;
using LightMediator;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LightAppFire.Application;

/// <summary>
/// Registers shared LightAppFire application services.
/// </summary>
public static class LightAppFireApplicationExtensions
{
    /// <summary>
    /// Registers core application services used by modules and middleware.
    /// </summary>
    public static IServiceCollection AddLightAppFireApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddScoped<IRequestContext, RequestContext>();
        services.TryAddSingleton<ISystemClock, SystemClock>();
        services.TryAddSingleton<ICurrentUser, SystemCurrentUser>();
        services.AddDomainEventDispatching();
        services.AddMemoryCache();
        services.TryAddSingleton<IQueryCache, MemoryQueryCache>();
        return services;
    }

    /// <summary>
    /// Registers the default LightMediator pipeline middleware used by modules.
    /// Order: logging (outer) → validation → query caching → transaction (inner).
    /// </summary>
    public static LightMediatorRegistration AddDefaultRequestMiddleware(
        this LightMediatorRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);

        return registration
            .AddOpenRequestMiddleware(typeof(LoggingMiddleware<,>))
            .AddOpenRequestMiddleware(typeof(ValidationMiddleware<,>))
            .AddOpenRequestMiddleware(typeof(QueryCachingMiddleware<,>))
            .AddOpenRequestMiddleware(typeof(TransactionMiddleware<,>));
    }
}
