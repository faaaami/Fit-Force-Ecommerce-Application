using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interfaces.Repositories;

public interface IProductRepository
{
    Task AddAsync(Product product);

    Task<Product?> GetByIdAsync(Guid id);

    Task<Product?> GetByIdIncludingDeletedAsync(Guid id);

    Task<List<Product>> GetAllAsync();

    Task<List<Product>> GetDeletedAsync();

    Task<List<Product>> SearchAsync(string keyword);

    Task<List<Product>> GetPagedAsync(int page, int pageSize);

    Task<List<Product>> GetFeaturedProductsAsync();

    Task<int> GetTotalProductsAsync();
    Task<List<Product>> GetAllProductsAsync();

    Task DeleteAsync(Product product);

    Task RestoreAsync(Product product);

    void Update(Product product);

    Task SaveChangesAsync();
}