using Teisti.API.Features.Categories;

namespace Teisti.API.Models;

public record ProductResponse(Guid Id, string Name, decimal Price, CategoryResponse Category);
