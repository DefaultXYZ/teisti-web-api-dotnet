using Teisti.API.Models;

namespace Teisti.API.UnitTest;

public static class TestObjects
{
    public static readonly Category Category = new(
        Guid.Parse("01234567-0123-0123-0123-012345678901"),
        "Test Category");
}
