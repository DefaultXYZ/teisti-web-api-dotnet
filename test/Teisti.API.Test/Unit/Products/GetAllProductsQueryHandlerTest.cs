using MockQueryable.NSubstitute;
using NSubstitute;
using Teisti.Application.Database;
using Teisti.Application.Products;
using Teisti.Domain.Models;

namespace Teisti.API.Test.Unit.Products;

public sealed class GetAllProductsQueryHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IProductsDbContext _productsDbContext;
    private readonly GetAllProductsQueryHandler _handler;

    private readonly Guid _categoryId = Guid.Parse("01234567-0123-0123-0123-012345678901");

    public GetAllProductsQueryHandlerTest()
    {
        _productsDbContext = Substitute.For<IProductsDbContext>();
        _handler = new GetAllProductsQueryHandler(_productsDbContext);
    }

    [Fact]
    public async Task HandleAsync_HasProducts_ShouldReturnAll()
    {
        // Arrange
        var expected = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _categoryId),
            new(Guid.NewGuid(), "Test2", 4.5m, _categoryId)
        };
        var mockedProductDbSet = expected.BuildMockDbSet();
        _productsDbContext.Products.Returns(mockedProductDbSet);

        // Act
        var result = await _handler.HandleAsync(new GetAllProductsQuery(), CancellationToken);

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
        var result = await _handler.HandleAsync(new GetAllProductsQuery(), CancellationToken);

        // Assert
        Assert.Empty(result);
    }
}
