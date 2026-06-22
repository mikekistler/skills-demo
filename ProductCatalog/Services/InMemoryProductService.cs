using System.Collections.Concurrent;
using ProductCatalog.Models;

namespace ProductCatalog.Services;

public class InMemoryProductService : IProductService
{
    private readonly ConcurrentDictionary<Guid, Product> _products = new();

    public IEnumerable<Product> GetAll(Category? category = null)
    {
        var products = _products.Values.AsEnumerable();

        if (category.HasValue)
        {
            products = products.Where(p => p.Category == category.Value);
        }

        return products;
    }

    public Product? GetById(Guid id)
    {
        _products.TryGetValue(id, out var product);
        return product;
    }

    public Product Create(Product product)
    {
        product.Id = Guid.NewGuid();
        _products[product.Id] = product;
        return product;
    }

    public Product? Update(Guid id, Product product)
    {
        if (!_products.ContainsKey(id))
        {
            return null;
        }

        product.Id = id;
        _products[id] = product;
        return product;
    }

    public bool Delete(Guid id)
    {
        return _products.TryRemove(id, out _);
    }
}
