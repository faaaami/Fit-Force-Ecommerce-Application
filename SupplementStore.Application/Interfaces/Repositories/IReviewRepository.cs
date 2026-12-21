using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interfaces.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetByProductIdAsync(Guid productId);
    Task<List<Review>> GetAllAsync();
    Task<Review?> GetByIdAsync(Guid id);
    Task<Review?> GetByUserAndProductAsync(Guid userId, Guid productId);

    // True when the user has an order for the product that wasn't cancelled.
    Task<bool> HasPurchasedAsync(Guid userId, Guid productId);

    Task AddAsync(Review review);
    void Remove(Review review);
    Task SaveChangesAsync();
}
