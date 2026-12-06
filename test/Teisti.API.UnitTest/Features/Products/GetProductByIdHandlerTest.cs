using NSubstitute;
using Teisti.API.Features.Products;
using Teisti.API.Features.Products.GetProductById;
using Teisti.API.Models;
using Teisti.API.Repositories;

namespace Teisti.API.UnitTest.Features.Products;

public sealed class GetProductByIdHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IProductsRepository _repository;
    private readonly GetProductByIdHandler _sut;

    private readonly Category _category = TestObjects.Category;

    private List<Product> _products = [];

    public GetProductByIdHandlerTest()
    {
        _repository = Substitute.For<IProductsRepository>();
        MockRepository();

        _sut = new GetProductByIdHandler(_repository);
    }

    [Fact]
    public async Task HandleAsync_HasProduct_ShouldReturn()
    {
        // Arrange
        var expected = ProductResponse.FromProduct(_products[0]);

        // Act
        var actual = await _sut.HandleAsync(
            new GetProductByIdQuery(expected.Id),
            CancellationToken);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task HandleAsync_NoProduct_ShouldReturnNull()
    {
        // Act
        var result = await _sut.HandleAsync(
            new GetProductByIdQuery(Guid.NewGuid()),
            CancellationToken);

        // Assert
        Assert.Null(result);
    }

    private void MockRepository()
    {
        _products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _category),
            new(Guid.NewGuid(), "Test2", 4.5m, _category)
        };
        _repository.GetByIdAsync(
            Arg.Any<Guid>(),
            Arg.Any<CancellationToken>())
            .Returns(info =>
            {
                return _products.FirstOrDefault(p => p.Id == info.Arg<Guid>());
            });
    }
}
