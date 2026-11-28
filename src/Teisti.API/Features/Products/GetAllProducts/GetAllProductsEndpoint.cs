using Microsoft.AspNetCore.Http.HttpResults;
using Teisti.API.Abstractions;

namespace Teisti.API.Features.Products.GetAllProducts;

public sealed class GetAllProductsEndpoint : IAppEndpoint
{
    public static void AddInto(RouteGroupBuilder builder)
    {
        builder.MapGet("/", HandleGetAll)
            .WithName(nameof(GetAllProducts));
    }

    private static async Task<Ok<List<ProductResponse>>> HandleGetAll(
        GetAllProductsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);
        return TypedResults.Ok(result);
    }
}
