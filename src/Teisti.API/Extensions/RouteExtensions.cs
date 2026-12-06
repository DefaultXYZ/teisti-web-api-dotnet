using Teisti.API.Abstractions;

namespace Teisti.API.Extensions;

public static class RouteExtensions
{
    public static RouteGroupBuilder Map<TEndpoint>(this RouteGroupBuilder builder) where TEndpoint : IAppEndpoint
    {
        TEndpoint.AddInto(builder);
        return builder;
    }
}
