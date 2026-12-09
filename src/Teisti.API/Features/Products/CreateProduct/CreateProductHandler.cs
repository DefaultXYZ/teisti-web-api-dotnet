using Teisti.API.Models;
using Teisti.API.Providers;
using Teisti.API.Repositories;

namespace Teisti.API.Features.Products.CreateProduct;

public class CreateProductHandler(
    IIdProvider idProvider,
    IProductRepository productRepository)
{
    public async Task<ProductResponse> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var newProduct = new Product(idProvider.NewId(), command.Name, command.Price, command.CategoryId);
        var insertedProduct = await productRepository.SaveAsync(newProduct, cancellationToken);
        return ProductResponse.FromProduct(insertedProduct);
    }
}
