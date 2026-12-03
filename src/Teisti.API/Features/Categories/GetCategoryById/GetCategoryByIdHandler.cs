using Microsoft.EntityFrameworkCore;
using Teisti.API.Database;

namespace Teisti.API.Features.Categories.GetCategoryById;

public class GetCategoryByIdHandler(
    IApplicationDbContext dbContext)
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
