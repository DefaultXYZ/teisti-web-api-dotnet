using MockQueryable.NSubstitute;
using NSubstitute;
using Teisti.API.Features.Products;
using Teisti.API.Features.Products.GetAllProducts;
using Teisti.Application.Database;
using Teisti.Domain.Models;

namespace Teisti.API.Test.Unit.Products;

public sealed class GetAllProductsHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IProductsDbContext _productsDbContext;
    private readonly GetAllProductsHandler _handler;

    private readonly Category _category = new(
        Guid.Parse("01234567-0123-0123-0123-012345678901"),
        "Test Category");

    public GetAllProductsHandlerTest()
    {
        _productsDbContext = Substitute.For<IProductsDbContext>();
        _handler = new GetAllProductsHandler(_productsDbContext);
    }

    [Fact]
    public async Task HandleAsync_HasProducts_ShouldReturnAll()
    {
        // Arrange
        var products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _category),
            new(Guid.NewGuid(), "Test2", 4.5m, _category)
        };
        var mockedProductDbSet = products.BuildMockDbSet();
        _productsDbContext.Products.Returns(mockedProductDbSet);
        var expected = products.Select(ProductResponse.FromProduct);

        // Act
        var result = await _handler.HandleAsync(CancellationToken);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task HandleAsync_NoProducts_ShouldReturnEmpty()
    {
        // Arrange
        var expected = new List<Product>();
        var mockedProductDbSet = expected.BuildMockDbSet();
        _productsDbContext.Products.Returns(mockedProductDbSet);

        // Act
        var result = await _handler.HandleAsync(CancellationToken);

        // Assert
        Assert.Empty(result);
    }
}
