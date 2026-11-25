using Teisti.Domain.Models;

namespace Teisti.API.Vertical.Categories;

public static class CategoryExtensions
{
    public static CategoryResponse ToResponse(this Category category)
    {
        return new CategoryResponse(category.Id, category.Name);
    }
}
