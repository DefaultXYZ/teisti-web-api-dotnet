using Microsoft.EntityFrameworkCore;
using Teisti.API.Database;
using Teisti.API.Providers;
using Teisti.Domain.Models;

namespace Teisti.API.Features.Products.CreateProduct;

public class CreateProductHandler(
    IApplicationDbContext dbContext,
    IIdProvider idProvider)
{
    public async Task<ProductResponse> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var newProduct = new Product(idProvider.NewId(), command.Name, command.Price, command.CategoryId);
        await dbContext.Products.AddAsync(newProduct, cancellationToken);
        await dbContext.ApplyChangesAsync(cancellationToken);
        var insertedProduct = await dbContext.Products
            .AsNoTracking()
            .Where(p => p.Id == newProduct.Id)
            .Include(p => p.Category)
            .FirstAsync(cancellationToken);
        return ProductResponse.FromProduct(insertedProduct);
    }
}
