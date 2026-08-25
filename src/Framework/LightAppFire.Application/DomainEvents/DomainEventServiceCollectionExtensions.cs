using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LightAppFire.Application.DomainEvents;

/// <summary>
/// Dependency injection helpers for domain event dispatch.
/// </summary>
public static class DomainEventServiceCollectionExtensions
{
    /// <summary>Registers the default domain event dispatcher.</summary>
    public static IServiceCollection AddDomainEventDispatching(this IServiceCollection services)
    {
        services.TryAddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        return services;
    }

    /// <summary>Registers a domain event handler implementation.</summary>
    public static IServiceCollection AddDomainEventHandler<TDomainEvent, THandler>(this IServiceCollection services)
        where TDomainEvent : Core.Domain.IDomainEvent
        where THandler : class, IDomainEventHandler<TDomainEvent>
    {
        services.AddScoped<IDomainEventHandler<TDomainEvent>, THandler>();
        return services;
    }
}
