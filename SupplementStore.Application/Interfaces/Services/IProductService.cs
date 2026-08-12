using SupplementStore.Application.DTOs.Products;

namespace SupplementStore.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductResponse> CreateAsync(CreateProductRequest request);

    Task<List<ProductResponse>> GetAllAsync(string? search = null);

    Task<ProductResponse?> GetByIdAsync(Guid id);

    Task<List<ProductResponse>> GetDeletedAsync();

    Task<List<ProductResponse>> GetByCategoryIdAsync(Guid categoryId);

    Task RestoreAsync(Guid id);

    Task<List<ProductResponse>> GetFeaturedProducts();

    Task<List<ProductResponse>> SearchAsync(string keyword);
    Task ToggleFeaturedAsync(Guid id, bool isFeatured);

    Task<List<ProductResponse>> GetPagedAsync(int page, int pageSize);

    Task UpdateAsync(Guid id, UpdateProductRequest request);

    Task DeleteAsync(Guid id);
}