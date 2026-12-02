namespace Teisti.Domain.Models;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;

    public Product(
        Guid id,
        string name,
        decimal price,
        Guid categoryId)
    {
        Id = id;
        Name = name;
        Price = price;
        CategoryId = categoryId;
    }

    public Product(
        Guid id,
        string name,
        decimal price,
        Category category) : this(
        id,
        name,
        price,
        category.Id)
    {
        Category = category;
    }
}
