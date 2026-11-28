using Microsoft.AspNetCore.Http.HttpResults;
using Teisti.API.Abstractions;
using Teisti.API.Extensions;

namespace Teisti.API.Features.Products.GetProductById;

public sealed class GetProductByIdEndpoint : IAppEndpoint
{
    public static void AddInto(RouteGroupBuilder builder)
    {
        builder.MapGet("/{id:guid}", HandleGetById)
            .WithName(nameof(GetProductById));
    }

    private static async Task<Results<Ok<ProductResponse>, NotFound>> HandleGetById(
        Guid id,
        GetProductByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetProductByIdQuery(id), cancellationToken);
        if (result == null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(result);
    }
}
