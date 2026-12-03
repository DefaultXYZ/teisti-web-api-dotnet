using Microsoft.EntityFrameworkCore;
using Teisti.Application.Database;

namespace Teisti.API.Features.Products.GetProductById;

public class GetProductByIdHandler(IProductsDbContext dbContext)
{
    public async Task<ProductResponse?> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.Id == query.Id)
            .FirstOrDefaultAsync(cancellationToken);
        return product != null ? ProductResponse.FromProduct(product) : null;
    }
}
