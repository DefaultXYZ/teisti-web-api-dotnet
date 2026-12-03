using System.ComponentModel.DataAnnotations;

namespace Teisti.API.Models;

public class Category
{
    public Guid Id { get; private set; }
    [MaxLength(355)] public string Name { get; private set; }

    public Category(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}
