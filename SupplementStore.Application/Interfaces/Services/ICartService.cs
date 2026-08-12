using SupplementStore.Application.DTOs.Cart;

namespace SupplementStore.Application.Interfaces.Services;

public interface ICartService
{
    Task AddToCartAsync(Guid userId, AddToCartRequest request);

    Task<List<object>> GetCartAsync(Guid userId);

    Task UpdateQuantityAsync(Guid cartItemId, int quantity);

    Task RemoveFromCartAsync(Guid cartItemId);

    Task ClearCartAsync(Guid userId);
}