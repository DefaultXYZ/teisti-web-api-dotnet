using Teisti.API.Features.Categories;
using Teisti.Domain.Models;

namespace Teisti.API.Features.Products;

public sealed record ProductResponse(
    Guid Id,
    string Name,
    decimal Price,
    CategoryResponse Category)
{
    public static readonly Func<Product, ProductResponse> FromProduct =
        p => new ProductResponse(
            p.Id,
            p.Name,
            p.Price,
            CategoryResponse.FromCategory(p.Category));
}
