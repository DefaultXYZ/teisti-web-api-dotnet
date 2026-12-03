using Microsoft.EntityFrameworkCore;
using Teisti.API.Database;

namespace Teisti.API.Features.Categories.GetAllCategories;

public class GetAllCategoriesHandler(IApplicationDbContext dbContext)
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
