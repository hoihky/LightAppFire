using LightAppFire.Application.DomainEvents;
using LightAppFire.Modules.Catalog.Domain.Events;
using Microsoft.Extensions.Logging;

namespace LightAppFire.Modules.Catalog.Application.DomainEvents;

/// <summary>
/// Logs product creation domain events.
/// </summary>
public sealed class ProductCreatedDomainEventHandler(ILogger<ProductCreatedDomainEventHandler> logger)
    : IDomainEventHandler<ProductCreatedDomainEvent>
{
    /// <inheritdoc />
    public Task HandleAsync(ProductCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Domain event: product {ProductId} created with name '{Name}'",
            domainEvent.ProductId,
            domainEvent.Name);

        return Task.CompletedTask;
    }
}

/// <summary>
/// Logs product update domain events.
/// </summary>
public sealed class ProductUpdatedDomainEventHandler(ILogger<ProductUpdatedDomainEventHandler> logger)
    : IDomainEventHandler<ProductUpdatedDomainEvent>
{
    /// <inheritdoc />
    public Task HandleAsync(ProductUpdatedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Domain event: product {ProductId} updated to name '{Name}'",
            domainEvent.ProductId,
            domainEvent.Name);

        return Task.CompletedTask;
    }
}

/// <summary>
/// Logs product deletion domain events.
/// </summary>
public sealed class ProductDeletedDomainEventHandler(ILogger<ProductDeletedDomainEventHandler> logger)
    : IDomainEventHandler<ProductDeletedDomainEvent>
{
    /// <inheritdoc />
    public Task HandleAsync(ProductDeletedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Domain event: product {ProductId} deleted",
            domainEvent.ProductId);

        return Task.CompletedTask;
    }
}
