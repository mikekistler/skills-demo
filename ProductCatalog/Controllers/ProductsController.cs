using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Models;
using ProductCatalog.Services;

namespace ProductCatalog.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Lists all products, optionally filtered by category.
    /// </summary>
    /// <param name="category">Optional category filter (Electronics, Clothing, Food, Books).</param>
    /// <returns>A list of products.</returns>
    /// <response code="200">Returns the list of products.</response>
    [HttpGet]
    [EndpointSummary("List all products")]
    [EndpointDescription("Retrieves all products in the catalog. Optionally filter by product category.")]
    [ProducesResponseType<IEnumerable<Product>>(StatusCodes.Status200OK)]
    public IActionResult GetAll([FromQuery] Category? category)
    {
        var products = _productService.GetAll(category);
        return Ok(products);
    }

    /// <summary>
    /// Gets a specific product by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the product.</param>
    /// <returns>The requested product.</returns>
    /// <response code="200">Returns the requested product.</response>
    /// <response code="404">Product not found.</response>
    [HttpGet("{id:guid}")]
    [EndpointSummary("Get a product by ID")]
    [EndpointDescription("Retrieves a single product by its unique identifier.")]
    [ProducesResponseType<Product>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(Guid id)
    {
        var product = _productService.GetById(id);
        if (product is null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    /// <summary>
    /// Creates a new product in the catalog.
    /// </summary>
    /// <param name="product">The product to create.</param>
    /// <returns>The newly created product.</returns>
    /// <response code="201">Product created successfully.</response>
    /// <response code="400">Invalid product data.</response>
    [HttpPost]
    [EndpointSummary("Create a new product")]
    [EndpointDescription("Adds a new product to the catalog. The product ID is generated automatically.")]
    [ProducesResponseType<Product>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] Product product)
    {
        var created = _productService.Create(product);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    /// <param name="id">The unique identifier of the product to update.</param>
    /// <param name="product">The updated product data.</param>
    /// <returns>The updated product.</returns>
    /// <response code="200">Product updated successfully.</response>
    /// <response code="404">Product not found.</response>
    /// <response code="400">Invalid product data.</response>
    [HttpPut("{id:guid}")]
    [EndpointSummary("Update an existing product")]
    [EndpointDescription("Updates all fields of an existing product identified by its unique ID.")]
    [ProducesResponseType<Product>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Update(Guid id, [FromBody] Product product)
    {
        var updated = _productService.Update(id, product);
        if (updated is null)
        {
            return NotFound();
        }
        return Ok(updated);
    }

    /// <summary>
    /// Deletes a product from the catalog.
    /// </summary>
    /// <param name="id">The unique identifier of the product to delete.</param>
    /// <response code="204">Product deleted successfully.</response>
    /// <response code="404">Product not found.</response>
    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete a product")]
    [EndpointDescription("Permanently removes a product from the catalog.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(Guid id)
    {
        var deleted = _productService.Delete(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}
