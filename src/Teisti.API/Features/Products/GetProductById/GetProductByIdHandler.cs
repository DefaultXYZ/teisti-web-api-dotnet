using Teisti.API.Repositories;

namespace Teisti.API.Features.Products.GetProductById;

public class GetProductByIdHandler(IProductRepository productRepository)
{
    public async Task<ProductResponse?> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(query.Id, cancellationToken);
        return product != null ? ProductResponse.FromProduct(product) : null;
    }
}
