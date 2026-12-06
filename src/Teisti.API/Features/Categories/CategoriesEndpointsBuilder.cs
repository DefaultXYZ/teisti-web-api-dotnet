using Teisti.API.Extensions;
using Teisti.API.Features.Categories.GetAllCategories;
using Teisti.API.Features.Categories.GetCategoryById;

namespace Teisti.API.Features.Categories;

public static class CategoriesEndpointsBuilder
{
    public static IEndpointRouteBuilder MapCategories(this IEndpointRouteBuilder builder)
    {
        builder.MapGroup("/categories")
            .WithTags("Categories")
            .Map<GetCategoryByIdEndpoint>()
            .Map<GetAllCategoriesEndpoint>();
        return builder;
    }
}
