using ProductCatalog.Models;

namespace ProductCatalog.DTOs;

/// <summary>Represents a product returned by the API.</summary>
public sealed record ProductResponse(
    int Id,
    string Name,
    string Description,
    decimal Price,
    Category Category,
    string ImageUrl,
    int Stock);
