using MockQueryable.NSubstitute;
using NSubstitute;
using Teisti.API.Database;
using Teisti.API.Features.Products;
using Teisti.API.Features.Products.GetAllProducts;
using Teisti.API.Models;

namespace Teisti.API.UnitTest.Features.Products;

public sealed class GetAllProductsHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IApplicationDbContext _dbContext;
    private readonly GetAllProductsHandler _handler;

    private readonly Category _category = new(
        Guid.Parse("01234567-0123-0123-0123-012345678901"),
        "Test Category");

    public GetAllProductsHandlerTest()
    {
        _dbContext = Substitute.For<IApplicationDbContext>();
        _handler = new GetAllProductsHandler(_dbContext);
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
        _dbContext.Products.Returns(mockedProductDbSet);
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
        _dbContext.Products.Returns(mockedProductDbSet);

        // Act
        var result = await _handler.HandleAsync(CancellationToken);

        // Assert
        Assert.Empty(result);
    }
}
