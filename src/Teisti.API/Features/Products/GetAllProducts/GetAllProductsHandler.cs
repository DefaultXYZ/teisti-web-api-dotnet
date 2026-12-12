using Teisti.API.Repositories;

namespace Teisti.API.Features.Products.GetAllProducts;

public class GetAllProductsHandler(
    IProductRepository productRepository)
{
    public async Task<List<ProductResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var products = await productRepository.GetAllAsync(cancellationToken);
        return products
            .Select(ProductResponse.FromProduct)
            .ToList();
    }
}
