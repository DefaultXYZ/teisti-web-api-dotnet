using Teisti.API.Features.Categories.GetAllCategories;
using Teisti.API.Features.Categories.GetCategoryById;

namespace Teisti.API.Features.Categories;

public static class CategoriesConfiguration
{
    public static IServiceCollection AddCategories(this IServiceCollection services)
    {
        return services.AddTransient<GetAllCategoriesHandler>()
            .AddTransient<GetCategoryByIdHandler>();
    }
}
