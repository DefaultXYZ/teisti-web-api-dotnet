using Microsoft.EntityFrameworkCore.ChangeTracking;
using MockQueryable.NSubstitute;
using NSubstitute;
using Teisti.API.Features.Products.CreateProduct;
using Teisti.Application.Database;
using Teisti.Domain.Models;
using Teisti.Domain.Providers;

namespace Teisti.API.Test.Unit.Products;

public sealed class CreateProductHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IProductsDbContext _productsDbContext;
    private readonly IIdProvider _idProvider;

    private readonly CreateProductHandler _sut;

    private readonly Category _category = new(
        Guid.Parse("01234567-0123-0123-0123-012345678901"),
        "Test Category");

    public CreateProductHandlerTest()
    {
        _productsDbContext = Substitute.For<IProductsDbContext>();
        _idProvider = Substitute.For<IIdProvider>();
        MockDatabase();

        _sut = new CreateProductHandler(_productsDbContext, _idProvider);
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
        await _productsDbContext.Products.Received()
            .AddAsync(
                Arg.Is<Product>(product => product.Id == expectedId &&
                                           product.Name == expected.Name &&
                                           product.Price == expected.Price &&
                                           product.CategoryId == _category.Id),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_IsValid_ShouldInvokeApplyChanges()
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
        await _productsDbContext.Received()
            .ApplyChangesAsync(CancellationToken);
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

    private void MockDatabase()
    {
        var products = new List<Product>
        {
            new(Guid.NewGuid(), "Test1", 1.2m, _category),
            new(Guid.NewGuid(), "Test2", 4.5m, _category)
        };
        var mockedProductDbSet = products.BuildMockDbSet();
#pragma warning disable CA2012
        mockedProductDbSet
            .AddAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>())
            .Returns(info =>
            {
                var product = info.Arg<Product>();
                products.Add(new Product(product.Id, product.Name, product.Price, _category));
                return default(ValueTask<EntityEntry<Product>>);
            });
#pragma warning restore CA2012
        _productsDbContext.Products.Returns(mockedProductDbSet);
    }
}
