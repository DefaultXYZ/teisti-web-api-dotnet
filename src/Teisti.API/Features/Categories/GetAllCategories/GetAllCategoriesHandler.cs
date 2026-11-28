using Microsoft.EntityFrameworkCore;
using Teisti.Application.Database;

namespace Teisti.API.Features.Categories.GetAllCategories;

public class GetAllCategoriesHandler(ICategoriesDbContext dbContext)
{
    public async Task<List<CategoryResponse>> HandleAsync(
        GetAllCategoriesQuery query,
        CancellationToken cancellationToken)
    {
        var categories = await dbContext.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(CategoryResponse.FromCategory)
            .ToListAsync(cancellationToken);
        return categories;
    }
}
