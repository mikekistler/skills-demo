using Microsoft.AspNetCore.Http.HttpResults;
using ProductCatalog.DTOs;
using ProductCatalog.Models;
using ProductCatalog.Services;

namespace ProductCatalog.Endpoints;

internal static class ProductEndpoints
{
    public static void MapProducts(this WebApplication app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/", async Task<Ok<IReadOnlyList<ProductResponse>>> (
            Category? category, IProductService service, CancellationToken ct) =>
        {
            var products = await service.GetAllAsync(category, ct);
            return TypedResults.Ok(products);
        })
        .WithName("ListProducts")
        .WithSummary("List all products")
        .WithDescription("Returns all products in the catalog. Optionally filter by category using the 'category' query parameter.");

        group.MapGet("/{id:int}", async Task<Results<Ok<ProductResponse>, NotFound>> (
            int id, IProductService service, CancellationToken ct) =>
        {
            var product = await service.GetByIdAsync(id, ct);
            return product is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(product);
        })
        .WithName("GetProductById")
        .WithSummary("Get a product by ID")
        .WithDescription("Returns the full details of a single product.");

        group.MapPost("/", async Task<Created<ProductResponse>> (
            CreateProductRequest request, IProductService service, CancellationToken ct) =>
        {
            var product = await service.CreateAsync(request, ct);
            return TypedResults.Created($"/api/products/{product.Id}", product);
        })
        .WithName("CreateProduct")
        .WithSummary("Create a new product")
        .WithDescription("Adds a new product to the catalog and returns the created product with its assigned ID.");

        group.MapPut("/{id:int}", async Task<Results<Ok<ProductResponse>, NotFound>> (
            int id, UpdateProductRequest request, IProductService service, CancellationToken ct) =>
        {
            var product = await service.UpdateAsync(id, request, ct);
            return product is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(product);
        })
        .WithName("UpdateProduct")
        .WithSummary("Update an existing product")
        .WithDescription("Replaces all fields of the specified product. Returns 404 if the product does not exist.");

        group.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (
            int id, IProductService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, ct);
            return deleted
                ? TypedResults.NoContent()
                : TypedResults.NotFound();
        })
        .WithName("DeleteProduct")
        .WithSummary("Delete a product")
        .WithDescription("Removes a product from the catalog. Returns 404 if the product does not exist.");
    }
}
