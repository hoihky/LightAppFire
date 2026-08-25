using LightAppFire.Abstractions;
using LightAppFire.Application.DomainEvents;
using LightAppFire.Core;
using LightAppFire.Core.Domain;
using LightAppFire.Core.Specifications;
using LightAppFire.Infrastructure.EntityFrameworkCore;
using LightAppFire.Infrastructure.EntityFrameworkCore.Outbox;
using LightAppFire.Modules.Catalog.Application.Abstractions;
using LightAppFire.Modules.Catalog.Domain.Entities;
using LightAppFire.Modules.Catalog.Domain.Events;
using LightAppFire.Modules.Catalog.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace LightAppFire.Infrastructure.EntityFrameworkCore.Tests;

public sealed class CatalogDbContextTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private ServiceProvider _services = null!;

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();

        _services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<ISystemClock, FixedClock>()
            .AddSingleton<ICurrentUser, TestCurrentUser>()
            .AddSingleton<RecordingProductCreatedHandler>()
            .AddSingleton<IDomainEventHandler<ProductCreatedDomainEvent>>(sp =>
                sp.GetRequiredService<RecordingProductCreatedHandler>())
            .AddDomainEventDispatching()
            .AddLightAppFireDbContext<CatalogDbContext>(options => options.UseSqlite(_connection))
            .BuildServiceProvider();

        await using var scope = _services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        await context.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        if (_services is not null)
            await _services.DisposeAsync();

        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task SaveChanges_persists_product_and_dispatches_domain_event()
    {
        await using var scope = _services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<ISystemClock>();
        var handler = scope.ServiceProvider.GetRequiredService<RecordingProductCreatedHandler>();

        var product = Product.Create("Monitor", 299m, clock.UtcNow);
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var stored = await context.Products.SingleAsync(item => item.Id == product.Id);
        Assert.Equal("Monitor", stored.Name);
        Assert.Equal("test-user", stored.CreatedBy);
        Assert.Single(handler.HandledEvents);
    }

    [Fact]
    public async Task Soft_delete_hides_product_from_default_queries()
    {
        await using var scope = _services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<ISystemClock>();

        var product = Product.Create("Keyboard", 49m, clock.UtcNow);
        context.Products.Add(product);
        await context.SaveChangesAsync();

        product.Delete(clock.UtcNow);
        await context.SaveChangesAsync();

        Assert.Empty(await context.Products.ToListAsync());
        Assert.Single(await context.Products.IgnoreQueryFilters().ToListAsync());
    }

    [Fact]
    public async Task SaveChanges_stores_outbox_message_for_domain_event()
    {
        await using var scope = _services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<ISystemClock>();

        context.Products.Add(Product.Create("Mouse", 19m, clock.UtcNow));
        await context.SaveChangesAsync();

        var outboxCount = await context.Set<OutboxMessage>().CountAsync();
        Assert.Equal(1, outboxCount);
    }

    private sealed class FixedClock : ISystemClock
    {
        public DateTimeOffset UtcNow { get; } = new(2026, 8, 25, 12, 0, 0, TimeSpan.Zero);
    }

    private sealed class TestCurrentUser : ICurrentUser
    {
        public string? UserId => "test-user";
    }

    private sealed class RecordingProductCreatedHandler : IDomainEventHandler<ProductCreatedDomainEvent>
    {
        public List<ProductCreatedDomainEvent> HandledEvents { get; } = [];

        public Task HandleAsync(ProductCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
        {
            HandledEvents.Add(domainEvent);
            return Task.CompletedTask;
        }
    }
}

public sealed class SpecificationEvaluatorTests
{
    private sealed class SampleEntity
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
    }

    private sealed class NameStartsWithSpecification : Specification<SampleEntity>
    {
        public NameStartsWithSpecification(string prefix)
        {
            AddCriteria(entity => entity.Name.StartsWith(prefix, StringComparison.Ordinal));
            ApplyOrderBy(entity => entity.Name);
            ApplyPaging(1, 2);
        }
    }

    [Fact]
    public void Apply_filters_orders_and_pages_in_memory()
    {
        var data = new List<SampleEntity>
        {
            new() { Id = 1, Name = "Alpha" },
            new() { Id = 2, Name = "Beta" },
            new() { Id = 3, Name = "Alpine" },
            new() { Id = 4, Name = "Gamma" },
        }.AsQueryable();

        var specification = new NameStartsWithSpecification("A");
        var result = SpecificationEvaluator.Apply(data, specification).ToList();

        Assert.Single(result);
        Assert.Equal("Alpine", result[0].Name);
    }
}

public sealed class EfUnitOfWorkTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private CatalogDbContext _context = null!;

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();

        _context = new CatalogDbContext(
            new DbContextOptionsBuilder<CatalogDbContext>().UseSqlite(_connection).Options,
            new NoOpDomainEventDispatcher(),
            NullLogger<BaseDbContext>.Instance);

        await _context.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task CommitTransactionAsync_persists_tracked_changes()
    {
        var unitOfWork = new EfUnitOfWork<CatalogDbContext>(_context);
        var product = Product.Create("Desk", 100m, DateTimeOffset.UtcNow);

        await unitOfWork.BeginTransactionAsync();
        _context.Products.Add(product);
        await unitOfWork.CommitTransactionAsync();

        var count = await _context.Products.CountAsync();
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task RollbackTransactionAsync_discards_transaction_without_throwing()
    {
        var unitOfWork = new EfUnitOfWork<CatalogDbContext>(_context);

        await unitOfWork.BeginTransactionAsync();
        await unitOfWork.RollbackTransactionAsync();

        Assert.Equal(0, await _context.Products.CountAsync());
    }

    private sealed class NoOpDomainEventDispatcher : IDomainEventDispatcher
    {
        public Task DispatchAsync(IReadOnlyCollection<IDomainEvent> domainEvents, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}

public sealed class EfProductRepositoryTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private ServiceProvider _services = null!;

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();

        _services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<ISystemClock, FixedClock>()
            .AddSingleton<ICurrentUser, AnonymousUser>()
            .AddDomainEventDispatching()
            .AddLightAppFireDbContext<CatalogDbContext>(options => options.UseSqlite(_connection))
            .AddScoped<IProductRepository, EfProductRepository>()
            .BuildServiceProvider();

        await using var scope = _services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<CatalogDbContext>().Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        if (_services is not null)
            await _services.DisposeAsync();

        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task Repository_supports_full_crud_lifecycle()
    {
        await using var scope = _services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var clock = scope.ServiceProvider.GetRequiredService<ISystemClock>();

        var product = Product.Create("Chair", 80m, clock.UtcNow);

        await unitOfWork.BeginTransactionAsync();
        await repository.AddAsync(product);
        await unitOfWork.CommitTransactionAsync();

        var fetched = await repository.GetByIdAsync(product.Id);
        Assert.NotNull(fetched);

        fetched.Update("Office Chair", 95m, clock.UtcNow);
        await repository.UpdateAsync(fetched);
        await unitOfWork.SaveChangesAsync();

        var (items, totalCount) = await repository.ListAsync(0, 10);
        Assert.Equal(1, totalCount);
        Assert.Equal("Office Chair", items[0].Name);

        var deleted = await repository.DeleteAsync(product.Id, clock.UtcNow);
        Assert.True(deleted);
        await unitOfWork.SaveChangesAsync();

        Assert.Null(await repository.GetByIdAsync(product.Id));
    }

    private sealed class FixedClock : ISystemClock
    {
        public DateTimeOffset UtcNow { get; } = new(2026, 8, 25, 15, 0, 0, TimeSpan.Zero);
    }

    private sealed class AnonymousUser : ICurrentUser
    {
        public string? UserId => null;
    }
}
