using LightAppFire.Abstractions;
using LightAppFire.Abstractions.Configuration;
using LightAppFire.Hosting;
using LightAppFire.Hosting.Api;
using LightAppFire.Hosting.Health;
using LightAppFire.Hosting.RateLimiting;
using LightAppFire.Modules.Catalog.Application;
using LightAppFire.Modules.Catalog.Application.Commands;
using LightAppFire.Modules.Catalog.Application.Queries;
using LightAppFire.Modules.Catalog.Infrastructure.Persistence;
using LightMediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LightAppFire.Modules.Catalog.Infrastructure;

/// <summary>
/// Registers catalog domain services, mediator handlers, and HTTP endpoints.
/// </summary>
public sealed class CatalogModule : IAppModule, IHealthCheckContributor
{
    /// <inheritdoc />
    public string Name => "Catalog";

    /// <inheritdoc />
    public IReadOnlyList<string> DependsOn { get; } = [];

    /// <inheritdoc />
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddCatalogPersistence(configuration);
        services.AddCatalogApplication();
    }

    /// <inheritdoc />
    public void ConfigureHealthChecks(IHealthChecksBuilder builder)
    {
        builder.AddDbContextCheck<CatalogDbContext>(
            "catalog-database",
            failureStatus: HealthStatus.Unhealthy,
            tags: ["ready", "db"]);
    }

    /// <inheritdoc />
    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var options = endpoints.ServiceProvider.GetRequiredService<IOptions<LightAppFireOptions>>().Value;
        var group = endpoints.MapVersionedApiGroup(options.ApiVersioning, "products", "Catalog");

        if (options.RateLimiting.Enabled)
            group.RequireRateLimiting(LightAppFireRateLimitingPolicy.Default);

        group.MapGet("/", ListProductsAsync)
            .WithName("ListProducts")
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:guid}", GetProductByIdAsync)
            .WithName("GetProductById")
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateProductAsync)
            .WithName("CreateProduct")
            .Produces(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:guid}", UpdateProductAsync)
            .WithName("UpdateProduct")
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapDelete("/{id:guid}", DeleteProductAsync)
            .WithName("DeleteProduct")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    /// <summary>Applies catalog database migrations at startup.</summary>
    public static async Task MigrateCatalogDatabaseAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<CatalogModule>>();

        logger.LogInformation("Applying catalog database migrations.");
        await context.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task<IResult> ListProductsAsync(
        [AsParameters] ListProductsRequest request,
        IMediator mediator,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var query = new ListProductsQuery(request.Page, request.PageSize);
        var result = await mediator.SendAsync(query, cancellationToken).ConfigureAwait(false);
        return result.ToHttpResult(httpContext);
    }

    private static async Task<IResult> GetProductByIdAsync(
        Guid id,
        IMediator mediator,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var result = await mediator
            .SendAsync(new GetProductByIdQuery(id), cancellationToken)
            .ConfigureAwait(false);

        return result.ToHttpResult(httpContext);
    }

    private static async Task<IResult> CreateProductAsync(
        CreateProductRequest request,
        IMediator mediator,
        HttpContext httpContext,
        IOptions<LightAppFireOptions> options,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(request.Name, request.Price);
        var result = await mediator.SendAsync(command, cancellationToken).ConfigureAwait(false);

        if (result.IsFailure)
            return result.ToHttpResult(httpContext);

        var location = ApiRouteBuilder.BuildResourcePath(options.Value.ApiVersioning, "products", result.Value.Id);
        return Results.Created(location, result.Value);
    }

    private static async Task<IResult> UpdateProductAsync(
        Guid id,
        UpdateProductRequest request,
        IMediator mediator,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(id, request.Name, request.Price);
        var result = await mediator.SendAsync(command, cancellationToken).ConfigureAwait(false);
        return result.ToHttpResult(httpContext);
    }

    private static async Task<IResult> DeleteProductAsync(
        Guid id,
        IMediator mediator,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var result = await mediator
            .SendAsync(new DeleteProductCommand(id), cancellationToken)
            .ConfigureAwait(false);

        return result.ToHttpResult(httpContext);
    }
}

/// <summary>HTTP request body for creating a product.</summary>
public sealed record CreateProductRequest(string Name, decimal Price);

/// <summary>HTTP request body for updating a product.</summary>
public sealed record UpdateProductRequest(string Name, decimal Price);

/// <summary>HTTP query parameters for listing products.</summary>
public sealed record ListProductsRequest(int Page = 1, int PageSize = 20);
