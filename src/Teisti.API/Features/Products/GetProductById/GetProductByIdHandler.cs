using Microsoft.EntityFrameworkCore;
using Teisti.Application.Database;

namespace Teisti.API.Features.Products.GetProductById;

public class GetProductByIdHandler(IProductsDbContext dbContext)
{
    public async Task<ProductResponse?> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .Where(p => p.Id == query.Id)
            .Select(ProductResponse.FromProduct)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
