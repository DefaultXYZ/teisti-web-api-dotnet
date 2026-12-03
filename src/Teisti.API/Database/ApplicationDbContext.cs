using Microsoft.EntityFrameworkCore;
using Teisti.API.Database.Configurations;
using Teisti.Application.Database;
using Teisti.Domain.Models;

namespace Teisti.API.Database;

internal class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options) : DbContext(options),
    ICategoriesDbContext,
    IProductsDbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        new CategoryEntityConfiguration().Configure(modelBuilder.Entity<Category>());
        new ProductEntityConfiguration().Configure(modelBuilder.Entity<Product>());
    }

    public async Task ApplyChangesAsync(CancellationToken cancellationToken = default)
    {
        await SaveChangesAsync(cancellationToken);
    }
}
