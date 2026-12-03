using Microsoft.EntityFrameworkCore;
using Teisti.API.Database.Configurations;
using Teisti.Domain.Models;

namespace Teisti.API.Database;

public interface IApplicationDbContext
{
    DbSet<Category> Categories { get; }
    DbSet<Product> Products { get; }
    Task ApplyChangesAsync(CancellationToken cancellationToken = default);
}

internal class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options) : DbContext(options),
    IApplicationDbContext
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
