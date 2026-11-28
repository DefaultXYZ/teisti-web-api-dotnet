using System.Linq.Expressions;
using Teisti.Domain.Models;

namespace Teisti.API.Features.Categories;

public sealed record CategoryResponse(
    Guid Id,
    string Name)
{
    public static readonly Expression<Func<Category, CategoryResponse>> FromCategory =
        c => new CategoryResponse(
            c.Id,
            c.Name);
}
