using LightAppFire.Core;
using LightAppFire.Modules.Catalog.Domain.Events;

namespace LightAppFire.Modules.Catalog.Domain.Entities;

/// <summary>
/// Catalog product aggregate root.
/// </summary>
public sealed partial class Product : AuditableAggregateRoot<Guid>
{
    /// <summary>Display name.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Unit price.</summary>
    public decimal Price { get; private set; }

    private Product()
    {
    }

    /// <summary>Creates a new product with validated invariants.</summary>
    public static Product Create(string name, decimal price, DateTimeOffset createdAtUtc)
    {
        Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Guard.AgainstNegative(price, nameof(price));

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Price = price,
        };

        product.RaiseDomainEvent(new ProductCreatedDomainEvent(
            product.Id,
            product.Name,
            product.Price,
            createdAtUtc));

        return product;
    }

    /// <summary>Updates mutable product fields.</summary>
    public void Update(string name, decimal price, DateTimeOffset updatedAtUtc)
    {
        Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Guard.AgainstNegative(price, nameof(price));

        Name = name.Trim();
        Price = price;

        RaiseDomainEvent(new ProductUpdatedDomainEvent(Id, Name, Price, updatedAtUtc));
    }

    /// <summary>Soft-deletes the product.</summary>
    public void Delete(DateTimeOffset deletedAtUtc)
    {
        MarkAsDeleted(deletedAtUtc);
        RaiseDomainEvent(new ProductDeletedDomainEvent(Id, deletedAtUtc));
    }
}
