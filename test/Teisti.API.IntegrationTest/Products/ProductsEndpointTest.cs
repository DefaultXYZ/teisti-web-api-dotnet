using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Teisti.API.Features.Products;
using Teisti.API.IntegrationTest.Configuration;
using Teisti.API.Models;

namespace Teisti.API.IntegrationTest.Products;

public sealed class ProductsEndpointTest : IAsyncLifetime
{
    private readonly ApplicationFactory _factory = new();
    private HttpClient _client;

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly Category _category = new(
        Guid.Parse("01234567-0123-0123-0123-012345678901"),
        "Test Category");

    public async ValueTask InitializeAsync()
    {
        await _factory.InitializeAsync();
        var clientOptions = new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        };
        _client = _factory.CreateClient(clientOptions);
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
    }

    [Fact]
    public async Task GetAllProducts_OnSuccess_ShouldReturnList()
    {
        // Arrange
        var categories = new List<Category>
        {
            _category
        };
        var products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _category),
            new(Guid.NewGuid(), "Test2", 2.3m, _category),
            new(Guid.NewGuid(), "Test3", 3.4m, _category)
        };
        await _factory.ExecuteDbAction(async context =>
        {
            await context.Categories.AddRangeAsync(categories);
            await context.Products.AddRangeAsync(products);
        });

        // Act
        var result = await _client.GetFromJsonAsync<List<ProductResponse>>("products/", CancellationToken);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(products.Count, result.Count);
        Assert.Equivalent(
            products.Select(p => (p.Name, p.Price)),
            result.Select(p => (p.Name, p.Price)));
    }

    [Fact]
    public async Task GetAllProducts_AfterPostNew_ShouldReturnList()
    {
        // Arrange
        var categories = new List<Category>
        {
            _category
        };
        await _factory.ExecuteDbAction(async context =>
        {
            await context.Categories.AddRangeAsync(categories);
        });
        var postMessage = await _client.PostAsJsonAsync(
            "products/",
            new { name = "Sushi", price = 42.01m, categoryId = _category.Id.ToString() },
            CancellationToken);
        Assert.Equal(HttpStatusCode.Created, postMessage.StatusCode);

        // Act
        var result = await _client.GetFromJsonAsync<List<ProductResponse>>(
            "products/",
            CancellationToken);

        // Assert
        Assert.NotNull(result);
        var item = Assert.Single(result);
        Assert.Equal("Sushi", item.Name);
        Assert.Equal(42.01m, item.Price);
    }
}
