using FluentValidation;
using LightAppFire.Application;
using LightAppFire.Application.DomainEvents;
using LightAppFire.Modules.Catalog.Application.DomainEvents;
using LightAppFire.Modules.Catalog.Application.Handlers;
using LightAppFire.Modules.Catalog.Domain.Events;
using LightMapper.DependencyInjection;
using LightMapper.Generated;
using LightMediator;
using Microsoft.Extensions.DependencyInjection;

namespace LightAppFire.Modules.Catalog.Application;

/// <summary>
/// Registers catalog application services including mediator handlers and mappers.
/// </summary>
public static class CatalogApplicationRegistration
{
    /// <summary>
    /// Adds catalog CQRS handlers, validators, middleware, and LightMapper registrations.
    /// </summary>
    public static IServiceCollection AddCatalogApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddValidatorsFromAssembly(typeof(CreateProductHandler).Assembly);

        services.AddDomainEventHandler<ProductCreatedDomainEvent, ProductCreatedDomainEventHandler>();
        services.AddDomainEventHandler<ProductUpdatedDomainEvent, ProductUpdatedDomainEventHandler>();
        services.AddDomainEventHandler<ProductDeletedDomainEvent, ProductDeletedDomainEventHandler>();

        services.AddLightMediator(registration =>
        {
            registration
                .RegisterModuleHandlers(typeof(CatalogApplicationRegistration).Assembly, "LightAppFire.Modules.Catalog")
                .AddDefaultRequestMiddleware()
                .Validate();
        });

        services.AddLightMapperMappers();
        return services;
    }
}
