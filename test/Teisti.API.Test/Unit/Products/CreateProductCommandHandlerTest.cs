using MockQueryable.NSubstitute;
using NSubstitute;
using Teisti.Application.Database;
using Teisti.Application.Products;
using Teisti.Domain.Models;
using Teisti.Domain.Providers;

namespace Teisti.API.Test.Unit.Products;

public sealed class CreateProductCommandHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IProductsDbContext _productsDbContext;
    private readonly IIdProvider _idProvider;
    private readonly CreateProductCommandHandler _handler;

    private readonly Guid _categoryId = Guid.Parse("01234567-0123-0123-0123-012345678901");

    public CreateProductCommandHandlerTest()
    {
        _productsDbContext = Substitute.For<IProductsDbContext>();
        _idProvider = Substitute.For<IIdProvider>();
        _handler = new CreateProductCommandHandler(_productsDbContext, _idProvider);
    }

    [Fact]
    public async Task HandleAsync_IsValid_ShouldInvokeAddAsync()
    {
        // Arrange
        var expectedId = Guid.NewGuid();
        _idProvider.NewId().Returns(expectedId);
        var expected = new Product(expectedId, "Expected", 42, _categoryId);
        var products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _categoryId),
            new(Guid.NewGuid(), "Test2", 4.5m, _categoryId)
        };
        var mockedProductDbSet = products.BuildMockDbSet();
        _productsDbContext.Products.Returns(mockedProductDbSet);

        // Act
        await _handler.HandleAsync(
            new CreateProductCommand(expected.Name, expected.Price, _categoryId),
            CancellationToken);

        // Assert
        await _productsDbContext.Products.Received()
            .AddAsync(
                Arg.Is<Product>(product => product.Id == expectedId &&
                                           product.Name == expected.Name &&
                                           product.Price == expected.Price &&
                                           product.CategoryId == _categoryId),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_IsValid_ShouldInvokeApplyChanges()
    {
        // Arrange
        var expectedId = Guid.NewGuid();
        _idProvider.NewId().Returns(expectedId);
        var expected = new Product(expectedId, "Expected", 42, _categoryId);
        var products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _categoryId),
            new(Guid.NewGuid(), "Test2", 4.5m, _categoryId)
        };
        var mockedProductDbSet = products.BuildMockDbSet();
        _productsDbContext.Products.Returns(mockedProductDbSet);

        // Act
        await _handler.HandleAsync(
            new CreateProductCommand(expected.Name, expected.Price, _categoryId),
            CancellationToken);

        // Assert
        await _productsDbContext.Received().ApplyChangesAsync(CancellationToken);
    }

    [Fact]
    public async Task HandleAsync_IsValid_ShouldReturnNewProduct()
    {
        // Arrange
        var expectedId = Guid.NewGuid();
        _idProvider.NewId().Returns(expectedId);
        var expected = new Product(expectedId, "Expected", 42, _categoryId);
        var products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _categoryId),
            new(Guid.NewGuid(), "Test2", 4.5m, _categoryId)
        };
        var mockedProductDbSet = products.BuildMockDbSet();
        _productsDbContext.Products.Returns(mockedProductDbSet);

        // Act
        var result = await _handler.HandleAsync(
            new CreateProductCommand(expected.Name, expected.Price, _categoryId),
            CancellationToken);

        // Assert
        Assert.Equal(expected.Id, result.Id);
        Assert.Equal(expected.Name, result.Name);
        Assert.Equal(expected.Price, result.Price);
        Assert.Equal(expected.CategoryId, _categoryId);
    }
}
