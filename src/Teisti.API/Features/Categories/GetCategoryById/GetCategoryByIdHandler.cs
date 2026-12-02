using Microsoft.EntityFrameworkCore;
using Teisti.Application.Database;

namespace Teisti.API.Features.Categories.GetCategoryById;

public class GetCategoryByIdHandler(
    ICategoriesDbContext dbContext)
{
    public async Task<CategoryResponse?> HandleAsync(
        GetCategoryByIdQuery query,
        CancellationToken cancellationToken)
    {
        var category = await dbContext.Categories
            .AsNoTracking()
            .Where(c => c.Id == query.Id)
            .FirstOrDefaultAsync(cancellationToken);
        return category != null ? CategoryResponse.FromCategory(category) : null;
    }
}
