using Category = Teisti.API.Models.Category;

namespace Teisti.API.Features.Categories;

public sealed record CategoryResponse(
    Guid Id,
    string Name)
{
    public static readonly Func<Category, CategoryResponse> FromCategory =
        c => new CategoryResponse(
            c.Id,
            c.Name);
}
