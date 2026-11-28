using Microsoft.AspNetCore.Http.HttpResults;

namespace Teisti.API.Features.Categories.GetCategoryById;

public static class GetCategoryByIdEndpoint
{
    public static void AddInto(IEndpointRouteBuilder builder)
    {
        builder.MapGet("/", HandleGetById)
            .WithName(nameof(HandleGetById));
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
