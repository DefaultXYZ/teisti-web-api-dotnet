using Teisti.API.Repositories;

namespace Teisti.API.Features.Categories.GetCategoryById;

public class GetCategoryByIdHandler(
    ICategoryRepository categoryRepository)
{
    public async Task<CategoryResponse?> HandleAsync(
        GetCategoryByIdQuery query,
        CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetById(query.Id, cancellationToken);
        return category != null ? CategoryResponse.FromCategory(category) : null;
    }
}
