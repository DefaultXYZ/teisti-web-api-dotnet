using Microsoft.EntityFrameworkCore;
using Teisti.Application.Database;

namespace Teisti.API.Features.Categories.GetAllCategories;

public class GetAllCategoriesHandler(ICategoriesDbContext dbContext)
{
    public async Task<List<CategoryResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var categories = await dbContext.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
        return categories
            .Select(CategoryResponse.FromCategory)
            .ToList();
    }
}
