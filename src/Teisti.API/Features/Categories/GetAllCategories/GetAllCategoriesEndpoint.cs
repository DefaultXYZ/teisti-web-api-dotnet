using Microsoft.AspNetCore.Http.HttpResults;

namespace Teisti.API.Features.Categories.GetAllCategories;

public static class GetAllCategoriesEndpoint
{
    public static void AddInto(IEndpointRouteBuilder builder)
    {
        builder.MapGet("/all", HandleGetAll)
            .WithName(nameof(HandleGetAll));
    }

    private static async Task<Ok<List<CategoryResponse>>> HandleGetAll(
        GetAllCategoriesHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetAllCategoriesQuery(), cancellationToken);
        return TypedResults.Ok(result);
    }
}
