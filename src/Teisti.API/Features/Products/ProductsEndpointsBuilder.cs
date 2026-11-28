using Teisti.API.Extensions;
using Teisti.API.Features.Products.CreateProduct;
using Teisti.API.Features.Products.GetAllProducts;
using Teisti.API.Features.Products.GetProductById;

namespace Teisti.API.Features.Products;

public static class ProductsEndpointsBuilder
{
    public static IEndpointRouteBuilder MapProducts(this IEndpointRouteBuilder builder)
    {
        builder.MapGroup("/products")
            .WithTags("Products")
            .Map<GetAllProductsEndpoint>()
            .Map<GetProductByIdEndpoint>()
            .Map<CreateProductEndpoint>();
        return builder;
    }
}
