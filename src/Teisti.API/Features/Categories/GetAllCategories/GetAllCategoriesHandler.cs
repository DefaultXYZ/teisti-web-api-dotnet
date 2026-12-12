using Teisti.API.Repositories;

namespace Teisti.API.Features.Categories.GetAllCategories;

public class GetAllCategoriesHandler(ICategoryRepository categoryRepository)
{
    public async Task<List<CategoryResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var categories = await categoryRepository.GetAllAsync(cancellationToken);
        return categories
            .Select(CategoryResponse.FromCategory)
            .ToList();
    }
}
