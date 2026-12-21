using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interfaces.Repositories;

public interface ICouponRepository
{
    Task<List<Coupon>> GetAllAsync();
    Task<Coupon?> GetByIdAsync(Guid id);
    Task<Coupon?> GetByCodeAsync(string code);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);

    // Per coupon: orders that aren't cancelled, and the discount they received.
    Task<Dictionary<Guid, (int Uses, decimal Discount)>> GetUsageAsync();
    Task<int> CountUsesAsync(Guid couponId);
    Task<int> CountUserUsesAsync(Guid couponId, Guid userId);
    Task<bool> UserHasOrdersAsync(Guid userId);

    Task<List<Product>> GetProductsAsync(IEnumerable<Guid> ids);
    Task<List<Category>> GetCategoriesAsync(IEnumerable<Guid> ids);

    Task AddAsync(Coupon coupon);
    void Remove(Coupon coupon);
    Task SaveChangesAsync();
}
