using Microsoft.EntityFrameworkCore.ChangeTracking;
using MockQueryable.NSubstitute;
using NSubstitute;
using Teisti.API.Database;
using Teisti.API.Models;
using Teisti.API.Repositories;

namespace Teisti.API.UnitTest.Repositories;

public class CategoryRepositoryTest
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    private readonly IApplicationDbContext _dbContext;

    private readonly CategoryRepository _sut;

    public CategoryRepositoryTest()
    {
        _dbContext = Substitute.For<IApplicationDbContext>();

        _sut = new CategoryRepository(_dbContext);
    }

    [Fact]
    public async Task GetAllAsync_HasData_ShouldReturn()
    {
        // Arrange
        var categories = new List<Category>
        {
            new(TestObjects.Guid03, "Test03"),
            new(TestObjects.Guid01, "Test01"),
            new(TestObjects.Guid02, "Test02")
        };
        BuildDatabase(categories);
        var expected = new List<Category>
        {
            new(TestObjects.Guid01, "Test01"),
            new(TestObjects.Guid02, "Test02"),
            new(TestObjects.Guid03, "Test03")
        };

        // Act
        var actual = await _sut.GetAllAsync(CancellationToken);

        // Assert
        Assert.Equivalent(expected, actual);
    }

    [Fact]
    public async Task GetByIdAsync_HasData_ShouldReturn()
    {
        // Arrange
        var categories = new List<Category>
        {
            new(TestObjects.Guid01, "Test01"),
            new(TestObjects.Guid02, "Test02")
        };
        BuildDatabase(categories);
        var expected = categories[1];

        // Act
        var actual = await _sut.GetByIdAsync(TestObjects.Guid02, CancellationToken);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task GetByIdAsync_HasNoItem_ShouldReturnNull()
    {
        // Arrange
        var categories = new List<Category>
        {
            new(TestObjects.Guid01, "Test01"),
            new(TestObjects.Guid02, "Test02")
        };
        BuildDatabase(categories);

        // Act
        var actual = await _sut.GetByIdAsync(TestObjects.Guid03, CancellationToken);

        // Assert
        Assert.Null(actual);
    }

    private void BuildDatabase(List<Category> categories)
    {
        var dbSet = categories.BuildMockDbSet();
        _dbContext.Categories.Received().Returns(dbSet);
#pragma warning disable CA2012
        dbSet
            .AddAsync(Arg.Any<Category>(), Arg.Any<CancellationToken>())
            .Returns(info =>
            {
                categories.Add(info.Arg<Category>());
                return default(ValueTask<EntityEntry<Category>>);
            });
#pragma warning restore CA2012
    }
}
