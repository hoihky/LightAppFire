using System.Net;
using System.Net.Http.Json;
using LightAppFire.Hosting;
using LightAppFire.Modules.Catalog.Application.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LightAppFire.Api.Host.Tests;

public sealed class CatalogApiTests : IClassFixture<CatalogApiFactory>
{
    private const string ProductsPath = "/api/v1/products";
    private readonly HttpClient _client;

    public CatalogApiTests(CatalogApiFactory factory) =>
        _client = factory.CreateClient();

    [Fact]
    public async Task Health_returns_ok()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_with_valid_payload_returns_created()
    {
        var response = await _client.PostAsJsonAsync(
            ProductsPath,
            new { name = "Notebook", price = 12.5m });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var product = await response.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(product);
        Assert.Equal("Notebook", product.Name);
        Assert.Equal(12.5m, product.Price);
        Assert.NotEqual(Guid.Empty, product.Id);
    }

    [Fact]
    public async Task CreateProduct_with_empty_name_returns_bad_request()
    {
        var response = await _client.PostAsJsonAsync(
            ProductsPath,
            new { name = "   ", price = 1m });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetProductById_returns_product_after_create()
    {
        var createResponse = await _client.PostAsJsonAsync(
            ProductsPath,
            new { name = "Pen", price = 2m });

        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(created);

        var getResponse = await _client.GetAsync($"{ProductsPath}/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var fetched = await getResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched.Id);
        Assert.Equal("Pen", fetched.Name);
    }

    [Fact]
    public async Task GetProductById_with_unknown_id_returns_not_found()
    {
        var response = await _client.GetAsync($"{ProductsPath}/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProduct_changes_name_and_price()
    {
        var created = await CreateProductAsync("Desk", 100m);

        var updateResponse = await _client.PutAsJsonAsync(
            $"{ProductsPath}/{created.Id}",
            new { name = "Standing Desk", price = 150m });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updated = await updateResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(updated);
        Assert.Equal("Standing Desk", updated.Name);
        Assert.Equal(150m, updated.Price);
    }

    [Fact]
    public async Task DeleteProduct_removes_product()
    {
        var created = await CreateProductAsync("Eraser", 1m);

        var deleteResponse = await _client.DeleteAsync($"{ProductsPath}/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"{ProductsPath}/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task ListProducts_returns_created_products()
    {
        await CreateProductAsync("Alpha", 1m);
        await CreateProductAsync("Beta", 2m);

        var response = await _client.GetAsync($"{ProductsPath}?page=1&pageSize=10");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<PagedProductsResponse>();
        Assert.NotNull(page);
        Assert.True(page.TotalCount >= 2);
        Assert.Contains(page.Items, item => item.Name == "Alpha");
        Assert.Contains(page.Items, item => item.Name == "Beta");
    }

    [Fact]
    public async Task CreateProduct_persists_to_database_and_survives_new_request()
    {
        var createResponse = await _client.PostAsJsonAsync(
            ProductsPath,
            new { name = "Persistent", price = 3.5m });

        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(created);

        var getResponse = await _client.GetAsync($"{ProductsPath}/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Correlation_id_is_returned_in_response_header()
    {
        const string correlationId = "test-correlation-id-12345";
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add(CorrelationIdMiddleware.HeaderName, correlationId);

        var response = await _client.SendAsync(request);

        Assert.True(response.Headers.TryGetValues(CorrelationIdMiddleware.HeaderName, out var values));
        Assert.Equal(correlationId, values.Single());
    }

    private async Task<ProductDto> CreateProductAsync(string name, decimal price)
    {
        var response = await _client.PostAsJsonAsync(ProductsPath, new { name, price });
        response.EnsureSuccessStatusCode();
        var product = await response.Content.ReadFromJsonAsync<ProductDto>();
        return product ?? throw new InvalidOperationException("Product response was empty.");
    }

    private sealed record PagedProductsResponse(
        IReadOnlyList<ProductDto> Items,
        int Page,
        int PageSize,
        int TotalCount,
        int TotalPages);
}
