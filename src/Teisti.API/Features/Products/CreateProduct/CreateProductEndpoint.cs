using Microsoft.AspNetCore.Http.HttpResults;
using Teisti.API.Abstractions;

namespace Teisti.API.Features.Products.CreateProduct;

public sealed class CreateProductEndpoint : IAppEndpoint
{
    public static void AddInto(RouteGroupBuilder builder)
    {
        builder.MapPost("/", HandlePost)
            .WithName(nameof(CreateProduct));
    }

    private static async Task<CreatedAtRoute<ProductResponse>> HandlePost(
        CreateProductCommand command,
        CreateProductHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(command, cancellationToken);
        return TypedResults.CreatedAtRoute(
            result,
            nameof(GetProductById),
            new { id = result.Id });
    }
}
