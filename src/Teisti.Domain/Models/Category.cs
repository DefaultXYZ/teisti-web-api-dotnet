namespace Teisti.Domain.Models;

public class Category
{
    public Guid Id;
    public string Name;

    public Category(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}
