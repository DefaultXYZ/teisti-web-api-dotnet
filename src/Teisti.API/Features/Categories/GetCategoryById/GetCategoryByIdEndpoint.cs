using Microsoft.AspNetCore.Http.HttpResults;
using Teisti.API.Abstractions;

namespace Teisti.API.Features.Categories.GetCategoryById;

public sealed class GetCategoryByIdEndpoint : IAppEndpoint
{
    public static void AddInto(RouteGroupBuilder builder)
    {
        builder.MapGet("/{id:guid}", HandleGetById)
            .WithName(nameof(GetCategoryById));
    }

    private static async Task<Results<Ok<CategoryResponse>, NotFound>> HandleGetById(
        Guid id,
        GetCategoryByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetCategoryByIdQuery(id), cancellationToken);
        if (result == null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(result);
    }
}
