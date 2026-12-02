using Teisti.API.Features.Products.CreateProduct;
using Teisti.API.Features.Products.GetAllProducts;
using Teisti.API.Features.Products.GetProductById;

namespace Teisti.API.Features.Products;

public static class ProductsConfiguration
{
    public static IServiceCollection AddProducts(this IServiceCollection services)
    {
        return services
            .AddTransient<CreateProductHandler>()
            .AddTransient<GetProductByIdHandler>()
            .AddTransient<GetAllProductsHandler>();
    }
}
