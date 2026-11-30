using MockQueryable.NSubstitute;
using NSubstitute;
using Teisti.Application.Database;
using Teisti.Application.Products;
using Teisti.Domain.Models;

namespace Teisti.API.Test.Unit.Products;

public sealed class GetProductByIdQueryHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IProductsDbContext _productsDbContext;
    private readonly GetProductByIdQueryHandler _handler;

    private readonly Guid _categoryId = Guid.Parse("01234567-0123-0123-0123-012345678901");

    public GetProductByIdQueryHandlerTest()
    {
        _productsDbContext = Substitute.For<IProductsDbContext>();
        _handler = new GetProductByIdQueryHandler(_productsDbContext);
    }

    [Fact]
    public async Task HandleAsync_HasProduct_ShouldReturn()
    {
        // Arrange
        var products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _categoryId),
            new(Guid.NewGuid(), "Test2", 4.5m, _categoryId)
        };
        var mockedProductDbSet = products.BuildMockDbSet();
        _productsDbContext.Products.Returns(mockedProductDbSet);
        var expected = products[0];

        // Act
        var result = await _handler.HandleAsync(
            new GetProductByIdQuery(expected.Id),
            CancellationToken);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task HandleAsync_NoProduct_ShouldReturnNull()
    {
        // Arrange
        var products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _categoryId),
            new(Guid.NewGuid(), "Test2", 4.5m, _categoryId)
        };
        var mockedProductDbSet = products.BuildMockDbSet();
        _productsDbContext.Products.Returns(mockedProductDbSet);

        // Act
        var result = await _handler.HandleAsync(
            new GetProductByIdQuery(Guid.NewGuid()),
            CancellationToken);

        // Assert
        Assert.Null(result);
    }
}
