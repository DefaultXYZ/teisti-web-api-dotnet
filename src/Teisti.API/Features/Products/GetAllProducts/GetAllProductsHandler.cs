using Microsoft.EntityFrameworkCore;
using Teisti.Application.Database;

namespace Teisti.API.Features.Products.GetAllProducts;

public class GetAllProductsHandler(IProductsDbContext dbContext)
{
    public async Task<List<ProductResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var products = await dbContext.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
        return products
            .Select(ProductResponse.FromProduct)
            .ToList();
    }
}
