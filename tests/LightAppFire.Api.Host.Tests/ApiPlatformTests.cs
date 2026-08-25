using System.Net;
using System.Net.Http.Json;
using LightAppFire.Abstractions.Configuration;
using LightAppFire.Modules.Catalog.Application.Dtos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LightAppFire.Api.Host.Tests;

public sealed class ApiPlatformTests : IClassFixture<CatalogApiFactory>
{
    private const string ProductsPath = "/api/v1/products";
    private readonly HttpClient _client;

    public ApiPlatformTests(CatalogApiFactory factory) =>
        _client = factory.CreateClient();

    [Fact]
    public async Task Health_ready_endpoint_reports_database_status()
    {
        var response = await _client.GetAsync("/health/ready");

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal("Healthy", body);
    }

    [Fact]
    public async Task Diagnostics_endpoint_lists_modules_in_development()
    {
        var response = await _client.GetAsync("/diagnostics");

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<DiagnosticsResponse>();
        Assert.NotNull(payload);
        Assert.Contains("Catalog", payload!.Modules);
        Assert.Equal("1", payload.ApiVersion);
    }

    [Fact]
    public async Task Cors_allows_configured_origin()
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, ProductsPath);
        request.Headers.Add("Origin", "http://localhost:3000");
        request.Headers.Add("Access-Control-Request-Method", "POST");

        var response = await _client.SendAsync(request);

        Assert.True(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Idempotency_key_replays_successful_post_response()
    {
        const string idempotencyKey = "create-product-key-001";
        var payload = new { name = "Idempotent", price = 4.5m };

        using var firstRequest = CreatePostRequest(payload, idempotencyKey);
        using var secondRequest = CreatePostRequest(payload, idempotencyKey);

        var firstResponse = await _client.SendAsync(firstRequest);
        var secondResponse = await _client.SendAsync(secondRequest);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, secondResponse.StatusCode);

        var first = await firstResponse.Content.ReadFromJsonAsync<ProductDto>();
        var second = await secondResponse.Content.ReadFromJsonAsync<ProductDto>();

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(first!.Id, second!.Id);
    }

    [Fact]
    public async Task Query_cache_is_invalidated_after_create()
    {
        var listBefore = await _client.GetAsync($"{ProductsPath}?page=1&pageSize=100");
        listBefore.EnsureSuccessStatusCode();
        var before = await listBefore.Content.ReadFromJsonAsync<PagedProductsResponse>();
        Assert.NotNull(before);

        var createResponse = await _client.PostAsJsonAsync(
            ProductsPath,
            new { name = "CacheBust", price = 9m });

        createResponse.EnsureSuccessStatusCode();

        var listAfter = await _client.GetAsync($"{ProductsPath}?page=1&pageSize=100");
        listAfter.EnsureSuccessStatusCode();
        var after = await listAfter.Content.ReadFromJsonAsync<PagedProductsResponse>();

        Assert.NotNull(after);
        Assert.True(after!.TotalCount >= before!.TotalCount + 1);
        Assert.Contains(after.Items, item => item.Name == "CacheBust");
    }

    private HttpRequestMessage CreatePostRequest(object payload, string idempotencyKey)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, ProductsPath)
        {
            Content = JsonContent.Create(payload),
        };

        request.Headers.Add("Idempotency-Key", idempotencyKey);
        return request;
    }

    private sealed record DiagnosticsResponse(
        string Framework,
        string Environment,
        string ApiVersion,
        IReadOnlyList<string> Modules);

    private sealed record PagedProductsResponse(
        IReadOnlyList<ProductDto> Items,
        int Page,
        int PageSize,
        int TotalCount,
        int TotalPages);
}

public sealed class RateLimitingApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"lightappfire-rate-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Catalog", $"Data Source={_databasePath}");
        builder.UseSetting("LightAppFire:RateLimiting:Enabled", "true");
        builder.UseSetting("LightAppFire:RateLimiting:PermitLimit", "2");
        builder.UseSetting("LightAppFire:RateLimiting:WindowSeconds", "60");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (File.Exists(_databasePath))
            File.Delete(_databasePath);
    }
}

public sealed class RateLimitingTests : IClassFixture<RateLimitingApiFactory>
{
    private readonly HttpClient _client;

    public RateLimitingTests(RateLimitingApiFactory factory) =>
        _client = factory.CreateClient();

    [Fact]
    public async Task Rate_limiter_returns_429_when_permit_limit_exceeded()
    {
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync("/api/v1/products")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync("/api/v1/products")).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await _client.GetAsync("/api/v1/products")).StatusCode);
    }
}
