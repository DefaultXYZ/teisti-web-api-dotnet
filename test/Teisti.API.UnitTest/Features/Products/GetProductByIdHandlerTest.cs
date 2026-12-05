using MockQueryable.NSubstitute;
using NSubstitute;
using Teisti.API.Database;
using Teisti.API.Features.Products;
using Teisti.API.Features.Products.GetProductById;
using Teisti.API.Models;

namespace Teisti.API.UnitTest.Features.Products;

public sealed class GetProductByIdHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IApplicationDbContext _dbContext;
    private readonly GetProductByIdHandler _handler;

    private readonly Category _category = new(
        Guid.Parse("01234567-0123-0123-0123-012345678901"),
        "Test Category");

    private List<Product> _products = [];

    public GetProductByIdHandlerTest()
    {
        _dbContext = Substitute.For<IApplicationDbContext>();
        MockDatabase();

        _handler = new GetProductByIdHandler(_dbContext);
    }

    [Fact]
    public async Task HandleAsync_HasProduct_ShouldReturn()
    {
        // Arrange
        var expected = ProductResponse.FromProduct(_products[0]);

        // Act
        var actual = await _handler.HandleAsync(
            new GetProductByIdQuery(expected.Id),
            CancellationToken);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task HandleAsync_NoProduct_ShouldReturnNull()
    {
        // Arrange
        var products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _category),
            new(Guid.NewGuid(), "Test2", 4.5m, _category)
        };
        var mockedProductDbSet = products.BuildMockDbSet();
        _dbContext.Products.Returns(mockedProductDbSet);

        // Act
        var result = await _handler.HandleAsync(
            new GetProductByIdQuery(Guid.NewGuid()),
            CancellationToken);

        // Assert
        Assert.Null(result);
    }

    private void MockDatabase()
    {
        _products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _category),
            new(Guid.NewGuid(), "Test2", 4.5m, _category)
        };
        var mockedProductDbSet = _products.BuildMockDbSet();
        _dbContext.Products.Returns(mockedProductDbSet);
    }
}
