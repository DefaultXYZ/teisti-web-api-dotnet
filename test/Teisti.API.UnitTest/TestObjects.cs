using Teisti.API.Models;

namespace Teisti.API.UnitTest;

public static class TestObjects
{
    public static Guid Guid01 => Guid.Parse("01234567-0123-0123-0123-012345678901");
    public static Guid Guid02 => Guid.Parse("01234567-0123-0123-0123-012345678902");
    public static Guid Guid03 => Guid.Parse("01234567-0123-0123-0123-012345678903");

    public static Category Category => new(Guid01, "Test Category");
}
