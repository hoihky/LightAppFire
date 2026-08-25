using LightAppFire.Core;
using LightAppFire.Core.Domain;
using LightAppFire.Modules.Catalog.Domain.Entities;
using LightAppFire.Modules.Catalog.Domain.Events;

namespace LightAppFire.Core.Tests;

public sealed class AggregateRootDomainEventTests
{
    private sealed record SampleDomainEvent(DateTimeOffset OccurredOn) : IDomainEvent;

    private sealed class SampleAggregate : AggregateRoot<Guid>
    {
        public void RaiseSampleEvent(DateTimeOffset occurredOn) =>
            RaiseDomainEvent(new SampleDomainEvent(occurredOn));
    }

    [Fact]
    public void RaiseDomainEvent_adds_event_and_clear_removes_it()
    {
        var aggregate = new SampleAggregate();
        var timestamp = new DateTimeOffset(2026, 8, 25, 8, 0, 0, TimeSpan.Zero);

        aggregate.RaiseSampleEvent(timestamp);

        Assert.Single(aggregate.DomainEvents);
        Assert.Equal(timestamp, ((SampleDomainEvent)aggregate.DomainEvents.Single()).OccurredOn);

        aggregate.ClearDomainEvents();
        Assert.Empty(aggregate.DomainEvents);
    }

    [Fact]
    public void RaiseDomainEvent_rejects_null_event()
    {
        var aggregate = new SampleAggregate();
        var method = typeof(AggregateRoot<Guid>)
            .GetMethod("RaiseDomainEvent", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;

        var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() =>
            method.Invoke(aggregate, [null!]));

        Assert.IsType<ArgumentNullException>(exception.InnerException);
    }
}

public sealed class AuditableAggregateRootTests
{
    private sealed class SampleAuditableAggregate : AuditableAggregateRoot<Guid>;

    [Fact]
    public void MarkAsDeleted_sets_soft_delete_fields()
    {
        var aggregate = new SampleAuditableAggregate();
        var deletedAt = new DateTimeOffset(2026, 8, 25, 9, 30, 0, TimeSpan.Zero);

        aggregate.MarkAsDeleted(deletedAt);

        Assert.True(aggregate.IsDeleted);
        Assert.Equal(deletedAt, aggregate.DeletedAt);
    }
}

public sealed class ProductDomainEventTests
{
    [Fact]
    public void Create_raises_product_created_domain_event()
    {
        var timestamp = new DateTimeOffset(2026, 8, 25, 10, 0, 0, TimeSpan.Zero);
        var product = Product.Create("Lamp", 25m, timestamp);

        var domainEvent = Assert.IsType<ProductCreatedDomainEvent>(product.DomainEvents.Single());
        Assert.Equal(product.Id, domainEvent.ProductId);
        Assert.Equal("Lamp", domainEvent.Name);
        Assert.Equal(timestamp, domainEvent.OccurredOn);
    }

    [Fact]
    public void Update_raises_product_updated_domain_event()
    {
        var timestamp = new DateTimeOffset(2026, 8, 25, 10, 0, 0, TimeSpan.Zero);
        var product = Product.Create("Lamp", 25m, timestamp);
        product.ClearDomainEvents();

        product.Update("Floor Lamp", 40m, timestamp.AddMinutes(5));

        var domainEvent = Assert.IsType<ProductUpdatedDomainEvent>(product.DomainEvents.Single());
        Assert.Equal("Floor Lamp", domainEvent.Name);
    }

    [Fact]
    public void Delete_raises_product_deleted_domain_event_and_marks_deleted()
    {
        var timestamp = new DateTimeOffset(2026, 8, 25, 10, 0, 0, TimeSpan.Zero);
        var product = Product.Create("Lamp", 25m, timestamp);

        product.Delete(timestamp.AddMinutes(10));

        Assert.True(product.IsDeleted);
        Assert.IsType<ProductDeletedDomainEvent>(product.DomainEvents.Last());
    }
}
