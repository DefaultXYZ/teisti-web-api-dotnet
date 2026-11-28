using Microsoft.EntityFrameworkCore;
using Teisti.Application.Database;

namespace Teisti.API.Features.Products.GetAllProducts;

public class GetAllProductsHandler(IProductsDbContext dbContext)
{
    public async Task<List<ProductResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .OrderBy(p => p.Name)
            .Select(ProductResponse.FromProduct)
            .ToListAsync(cancellationToken);
    }
}
