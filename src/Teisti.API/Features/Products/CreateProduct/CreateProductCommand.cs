using System.ComponentModel.DataAnnotations;

namespace Teisti.API.Features.Products.CreateProduct;

public record CreateProductCommand(
    [Required] string Name,
    [Required, Range(0.01, double.MaxValue)]
    decimal Price,
    [Required] Guid CategoryId);
