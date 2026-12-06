using NSubstitute;
using Teisti.API.Features.Products;
using Teisti.API.Features.Products.GetAllProducts;
using Teisti.API.Models;
using Teisti.API.Repositories;

namespace Teisti.API.UnitTest.Features.Products;

public sealed class GetAllProductsHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IProductsRepository _repository;
    private readonly GetAllProductsHandler _sut;

    private readonly Category _category = TestObjects.Category;

    public GetAllProductsHandlerTest()
    {
        _repository = Substitute.For<IProductsRepository>();

        _sut = new GetAllProductsHandler(_repository);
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
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(products);
        var expected = products.Select(ProductResponse.FromProduct);

        // Act
        var result = await _sut.HandleAsync(CancellationToken);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task HandleAsync_NoProducts_ShouldReturnEmpty()
    {
        // Arrange
        var expected = new List<Product>();
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(expected);

        // Act
        var result = await _sut.HandleAsync(CancellationToken);

        // Assert
        Assert.Empty(result);
    }
}
