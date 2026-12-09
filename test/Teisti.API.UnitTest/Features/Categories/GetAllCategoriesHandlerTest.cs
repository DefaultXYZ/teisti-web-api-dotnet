using NSubstitute;
using Teisti.API.Features.Categories;
using Teisti.API.Features.Categories.GetAllCategories;
using Teisti.API.Models;
using Teisti.API.Repositories;

namespace Teisti.API.UnitTest.Features.Categories;

public class GetAllCategoriesHandlerTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly ICategoryRepository _repository;
    private readonly GetAllCategoriesHandler _sut;

    public GetAllCategoriesHandlerTest()
    {
        _repository = Substitute.For<ICategoryRepository>();

        _sut = new GetAllCategoriesHandler(_repository);
    }

    [Fact]
    public async Task HandleAsync_HasCategories_ShouldReturnAll()
    {
        // Arrange
        var categories = new List<Category>
        {
            new(Guid.NewGuid(), "Test1"),
            new(Guid.NewGuid(), "Test2")
        };
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(categories);
        var expected = categories.Select(CategoryResponse.FromCategory);

        // Act
        var actual = await _sut.HandleAsync(CancellationToken);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task HandleAsync_NoCategories_ShouldReturnEmpty()
    {
        // Arrange
        var categories = new List<Category>();
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(categories);

        // Act
        var actual = await _sut.HandleAsync(CancellationToken);

        // Assert
        Assert.Empty(actual);
    }
}
