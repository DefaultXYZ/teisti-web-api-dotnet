namespace Teisti.API.Providers;

public interface IIdProvider
{
    Guid NewId();
}

internal class IdProvider : IIdProvider
{
    public Guid NewId()
    {
        return Guid.CreateVersion7();
    }
}
