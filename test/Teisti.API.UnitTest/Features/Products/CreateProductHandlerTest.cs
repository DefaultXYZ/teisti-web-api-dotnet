using NSubstitute;
using Teisti.API.Features.Products.CreateProduct;
using Teisti.API.Models;
using Teisti.API.Providers;
using Teisti.API.Repositories;

namespace Teisti.API.UnitTest.Features.Products;

public sealed class CreateProductHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IProductsRepository _repository;
    private readonly IIdProvider _idProvider;

    private readonly CreateProductHandler _sut;

    private readonly Category _category = TestObjects.Category;

    public CreateProductHandlerTest()
    {
        _idProvider = Substitute.For<IIdProvider>();
        _repository = Substitute.For<IProductsRepository>();
        MockRepository();

        _sut = new CreateProductHandler(_idProvider, _repository);
    }

    [Fact]
    public async Task HandleAsync_IsValid_ShouldInvokeAddAsync()
    {
        // Arrange
        var expectedId = Guid.NewGuid();
        _idProvider.NewId().Returns(expectedId);
        var expected = new Product(expectedId, "Expected", 42, _category);

        // Act
        await _sut.HandleAsync(
            new CreateProductCommand(expected.Name, expected.Price, _category.Id),
            CancellationToken);

        // Assert
        await _repository.SaveAsync(
            Arg.Is<Product>(product => product.Id == expectedId &&
                                       product.Name == expected.Name &&
                                       product.Price == expected.Price &&
                                       product.CategoryId == _category.Id),
            Arg.Is(CancellationToken));
    }

    [Fact]
    public async Task HandleAsync_IsValid_ShouldReturnNewProduct()
    {
        // Arrange
        var expectedId = Guid.NewGuid();
        _idProvider.NewId().Returns(expectedId);
        var expected = new Product(expectedId, "Expected", 42, _category);

        // Act
        var result = await _sut.HandleAsync(
            new CreateProductCommand(expected.Name, expected.Price, _category.Id),
            CancellationToken);

        // Assert
        Assert.Equal(expected.Id, result.Id);
        Assert.Equal(expected.Name, result.Name);
        Assert.Equal(expected.Price, result.Price);
        Assert.Equal(expected.CategoryId, result.Category.Id);
    }

    private void MockRepository()
    {
        _repository.SaveAsync(
                Arg.Any<Product>(),
                Arg.Any<CancellationToken>())
            .Returns(info =>
            {
                var arg = info.Arg<Product>();
                var product = new Product(arg.Id, arg.Name, arg.Price, _category);
                return product;
            });
    }
}
