using ProductCatalog.DTOs;
using ProductCatalog.Models;

namespace ProductCatalog.Services;

internal sealed class InMemoryProductService : IProductService
{
    private readonly List<Product> _products = [];
    private int _nextId = 1;
    private readonly Lock _lock = new();

    public Task<IReadOnlyList<ProductResponse>> GetAllAsync(Category? category, CancellationToken ct)
    {
        lock (_lock)
        {
            IEnumerable<Product> query = _products;
            if (category.HasValue)
            {
                query = query.Where(p => p.Category == category.Value);
            }

            var result = query.Select(ToResponse).ToList();
            return Task.FromResult<IReadOnlyList<ProductResponse>>(result);
        }
    }

    public Task<ProductResponse?> GetByIdAsync(int id, CancellationToken ct)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product is null ? null : ToResponse(product));
        }
    }

    public Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct)
    {
        lock (_lock)
        {
            var product = new Product
            {
                Id = _nextId++,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Category = request.Category,
                ImageUrl = request.ImageUrl,
                Stock = request.Stock
            };

            _products.Add(product);
            return Task.FromResult(ToResponse(product));
        }
    }

    public Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is null)
            {
                return Task.FromResult<ProductResponse?>(null);
            }

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.Category = request.Category;
            product.ImageUrl = request.ImageUrl;
            product.Stock = request.Stock;

            return Task.FromResult<ProductResponse?>(ToResponse(product));
        }
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is null)
            {
                return Task.FromResult(false);
            }

            _products.Remove(product);
            return Task.FromResult(true);
        }
    }

    private static ProductResponse ToResponse(Product p) =>
        new(p.Id, p.Name, p.Description, p.Price, p.Category, p.ImageUrl, p.Stock);
}
