using Teisti.API.Repositories;

namespace Teisti.API.Features.Products.GetAllProducts;

public class GetAllProductsHandler(
    IProductsRepository productsRepository)
{
    public async Task<List<ProductResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var products = await productsRepository.GetAllAsync(cancellationToken);
        return products
            .Select(ProductResponse.FromProduct)
            .ToList();
    }
}
