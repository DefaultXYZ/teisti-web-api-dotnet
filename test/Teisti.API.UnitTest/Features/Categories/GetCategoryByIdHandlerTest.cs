using NSubstitute;
using Teisti.API.Features.Categories;
using Teisti.API.Features.Categories.GetCategoryById;
using Teisti.API.Models;
using Teisti.API.Repositories;

namespace Teisti.API.UnitTest.Features.Categories;

public sealed class GetCategoryByIdHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly ICategoryRepository _repository;

    private readonly GetCategoryByIdHandler _sut;

    public GetCategoryByIdHandlerTest()
    {
        _repository = Substitute.For<ICategoryRepository>();

        _sut = new GetCategoryByIdHandler(_repository);
    }

    [Fact]
    public async Task HandleAsync_HasCategoryById_ShouldReturn()
    {
        // Arrange
        var category = new Category(TestObjects.Guid01, "Test");
        _repository.GetByIdAsync(Arg.Is(TestObjects.Guid01), Arg.Any<CancellationToken>()).Returns(category);
        var expected = CategoryResponse.FromCategory.Invoke(category);

        // Act
        var actual = await _sut.HandleAsync(new GetCategoryByIdQuery(TestObjects.Guid01), CancellationToken);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task HandleAsync_HasNoCategoryById_ShouldReturnNull()
    {
        // Arrange
        _repository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(null as Category);

        // Act
        var actual = await _sut.HandleAsync(new GetCategoryByIdQuery(TestObjects.Guid02), CancellationToken);

        // Assert
        Assert.Null(actual);
    }
}
