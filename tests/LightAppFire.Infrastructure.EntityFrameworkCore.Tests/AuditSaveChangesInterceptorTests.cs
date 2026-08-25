using LightAppFire.Abstractions;
using LightAppFire.Application.DomainEvents;
using LightAppFire.Infrastructure.EntityFrameworkCore;
using LightAppFire.Modules.Catalog.Domain.Entities;
using LightAppFire.Modules.Catalog.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LightAppFire.Infrastructure.EntityFrameworkCore.Tests;

public sealed class AuditSaveChangesInterceptorTests : IAsyncLifetime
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
            .AddSingleton<ICurrentUser, NamedUser>()
            .AddDomainEventDispatching()
            .AddLightAppFireDbContext<CatalogDbContext>(options => options.UseSqlite(_connection))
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
    public async Task Interceptor_sets_created_and_modified_metadata()
    {
        await using var scope = _services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<ISystemClock>();

        var product = Product.Create("Shelf", 55m, clock.UtcNow);
        context.Products.Add(product);
        await context.SaveChangesAsync();

        Assert.Equal(clock.UtcNow, product.CreatedAt);
        Assert.Equal("auditor", product.CreatedBy);

        product.Update("Wall Shelf", 65m, clock.UtcNow.AddMinutes(1));
        await context.SaveChangesAsync();

        Assert.Equal(clock.UtcNow, product.ModifiedAt);
        Assert.Equal("auditor", product.ModifiedBy);
    }

    [Fact]
    public async Task Interceptor_uses_system_actor_when_user_is_missing()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        await using var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<ISystemClock, FixedClock>()
            .AddSingleton<ICurrentUser, AnonymousUser>()
            .AddDomainEventDispatching()
            .AddLightAppFireDbContext<CatalogDbContext>(options => options.UseSqlite(connection))
            .BuildServiceProvider();

        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        await context.Database.EnsureCreatedAsync();
        var clock = scope.ServiceProvider.GetRequiredService<ISystemClock>();

        context.Products.Add(Product.Create("Rug", 30m, clock.UtcNow));
        await context.SaveChangesAsync();

        var stored = await context.Products.SingleAsync();
        Assert.Equal("system", stored.CreatedBy);
    }

    private sealed class FixedClock : ISystemClock
    {
        public DateTimeOffset UtcNow { get; } = new(2026, 8, 25, 16, 0, 0, TimeSpan.Zero);
    }

    private sealed class NamedUser : ICurrentUser
    {
        public string? UserId => "auditor";
    }

    private sealed class AnonymousUser : ICurrentUser
    {
        public string? UserId => null;
    }
}
