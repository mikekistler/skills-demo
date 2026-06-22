using ProductCatalog.Models;

namespace ProductCatalog.Services;

public interface IProductService
{
    IEnumerable<Product> GetAll(Category? category = null);
    Product? GetById(Guid id);
    Product Create(Product product);
    Product? Update(Guid id, Product product);
    bool Delete(Guid id);
}
