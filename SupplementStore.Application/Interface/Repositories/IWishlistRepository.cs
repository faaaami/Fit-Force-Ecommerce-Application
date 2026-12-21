using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interface.Repositories
{
    public interface IWishlistRepository
    {
        Task AddAsync(WishlistItem item);

        Task<List<WishlistItem>> GetByUserIdAsync(Guid userId);

        Task<WishlistItem?> GetByIdAsync(Guid id);

        Task DeleteAsync(WishlistItem item);

        Task SaveChangesAsync();
    }
}