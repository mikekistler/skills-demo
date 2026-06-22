using ProductCatalog.DTOs;
using ProductCatalog.Models;

namespace ProductCatalog.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(Category? category, CancellationToken ct);
    Task<ProductResponse?> GetByIdAsync(int id, CancellationToken ct);
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct);
    Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
