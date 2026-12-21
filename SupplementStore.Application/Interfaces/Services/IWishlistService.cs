namespace SupplementStore.Application.Interfaces.Services;

public interface IWishlistService
{
    Task AddToWishlistAsync(Guid userId, Guid productId);

    Task<List<object>> GetAsync(Guid userId);

    Task RemoveFromWishlistAsync(Guid userId, Guid wishlistId);
}