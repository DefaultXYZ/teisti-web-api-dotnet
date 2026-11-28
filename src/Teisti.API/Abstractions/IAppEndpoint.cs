namespace Teisti.API.Abstractions;

public interface IAppEndpoint
{
    static abstract void AddInto(RouteGroupBuilder builder);
}
