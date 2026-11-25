using Microsoft.EntityFrameworkCore;
using Teisti.Domain.Models;

namespace Teisti.Application.Database;

public interface ICategoriesDbContext : IEntityDbContext
{
    DbSet<Category> Categories { get; }
}
