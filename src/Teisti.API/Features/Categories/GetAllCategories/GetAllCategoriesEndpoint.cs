using Microsoft.AspNetCore.Http.HttpResults;
using Teisti.API.Abstractions;

namespace Teisti.API.Features.Categories.GetAllCategories;

public sealed class GetAllCategoriesEndpoint : IAppEndpoint
{
    public static void AddInto(RouteGroupBuilder builder)
    {
        builder.MapGet("/", HandleGetAll)
            .WithName(nameof(GetAllCategories));
    }

    private static async Task<Ok<List<CategoryResponse>>> HandleGetAll(
        GetAllCategoriesHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);
        return TypedResults.Ok(result);
    }
}
