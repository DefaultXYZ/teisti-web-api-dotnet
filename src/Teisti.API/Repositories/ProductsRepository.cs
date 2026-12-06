using Microsoft.EntityFrameworkCore;
using Teisti.API.Database;
using Teisti.API.Models;

namespace Teisti.API.Repositories;

public interface IProductsRepository
{
    Task<Product> SaveAsync(
        Product product,
        CancellationToken cancellationToken = default);

    Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}

internal class ProductsRepository(
    IApplicationDbContext dbContext) : IProductsRepository
{
    public async Task<Product> SaveAsync(
        Product product,
        CancellationToken cancellationToken)
    {
        await dbContext.Products.AddAsync(product, cancellationToken);
        await dbContext.ApplyChangesAsync(cancellationToken);
        var insertedProduct = await dbContext.Products
            .AsNoTracking()
            .Where(p => p.Id == product.Id)
            .Include(p => p.Category)
            .FirstAsync(cancellationToken);
        return insertedProduct;
    }

    public async Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
