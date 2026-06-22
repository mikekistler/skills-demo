using System.ComponentModel.DataAnnotations;
using ProductCatalog.Models;

namespace ProductCatalog.DTOs;

/// <summary>Payload for creating a new product in the catalog.</summary>
public sealed record CreateProductRequest
{
    /// <summary>The product name.</summary>
    [Required, MaxLength(200)]
    public required string Name { get; init; }

    /// <summary>A detailed description of the product.</summary>
    [Required, MaxLength(2000)]
    public required string Description { get; init; }

    /// <summary>The product price in USD.</summary>
    [Range(0.01, 999999.99)]
    public required decimal Price { get; init; }

    /// <summary>The product category.</summary>
    public required Category Category { get; init; }

    /// <summary>URL of the product image.</summary>
    [Required, Url, MaxLength(500)]
    public required string ImageUrl { get; init; }

    /// <summary>Number of units available in stock.</summary>
    [Range(0, int.MaxValue)]
    public required int Stock { get; init; }
}
