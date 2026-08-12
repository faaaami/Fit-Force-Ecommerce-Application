using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interfaces.Repositories;

public interface ICartRepository
{
    Task AddAsync(CartItem item);

    Task<List<CartItem>> GetByUserIdAsync(Guid userId);

    Task<CartItem?> GetByIdAsync(Guid id);

    Task DeleteAsync(CartItem item);

    Task DeleteRangeAsync(List<CartItem> items);

    Task SaveChangesAsync();
}