using System.Linq.Expressions;
using Teisti.API.Features.Categories;
using Teisti.Domain.Models;

namespace Teisti.API.Features.Products;

public sealed record ProductResponse(
    Guid Id,
    string Name,
    decimal Price,
    CategoryResponse Category)
{
    public static readonly Expression<Func<Product, ProductResponse>> FromProduct =
        p => new ProductResponse(
            p.Id,
            p.Name,
            p.Price,
            new CategoryResponse(p.Category.Id, p.Category.Name)
        );
}
