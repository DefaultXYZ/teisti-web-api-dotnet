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
        return await dbContext.Categories
            .Where(c => c.Id == query.Id)
            .Select(CategoryResponse.FromCategory)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
