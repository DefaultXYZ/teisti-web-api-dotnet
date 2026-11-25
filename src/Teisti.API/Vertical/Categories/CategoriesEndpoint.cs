using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Teisti.Application.Database;

namespace Teisti.API.Vertical.Categories;

public static class CategoriesEndpoint
{
    public static void MapInto(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/categories")
            .WithTags("Categories");
        group.MapGet("/", GetCategories)
            .WithName(nameof(GetCategories));
    }

    private static async Task<Ok<List<CategoryResponse>>> GetCategories(
        ICategoriesDbContext context,
        CancellationToken cancellationToken)
    {
        var result = await context.Categories.AsNoTracking()
            .Select(c => c.ToResponse())
            .ToListAsync(cancellationToken);
        return TypedResults.Ok(result);
    }
}
