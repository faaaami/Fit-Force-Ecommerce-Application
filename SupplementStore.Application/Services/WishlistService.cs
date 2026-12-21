using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class WishlistService : IWishlistService
{
    private readonly IWishlistRepository _wishlistRepository;
    private readonly IProductRepository _productRepository;

    public WishlistService(
        IWishlistRepository wishlistRepository,
        IProductRepository productRepository)
    {
        _wishlistRepository = wishlistRepository;
        _productRepository = productRepository;
    }

    public async Task AddToWishlistAsync(Guid userId, Guid productId)
    {
        var product =
            await _productRepository.GetByIdAsync(productId);

        if (product == null)
            throw new Exception("Product not found");

        var existing =
            (await _wishlistRepository.GetByUserIdAsync(userId))
            .FirstOrDefault(x => x.ProductId == productId);

        if (existing != null)
            return;

        var item = new WishlistItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ProductId = productId
        };

        await _wishlistRepository.AddAsync(item);
        await _wishlistRepository.SaveChangesAsync();
    }

    public async Task<List<object>> GetAsync(Guid userId)
    {
        var items =
            await _wishlistRepository.GetByUserIdAsync(userId);

        return items.Select(x => new
        {
            WishlistId = x.Id,

            Id = x.Product!.Id,
            Name = x.Product.Name,
            Description = x.Product.Description,
            Price = x.Product.Price,
            ImageUrl = x.Product.ImageUrl,
            CategoryId = x.Product.CategoryId
        })
        .Cast<object>()
        .ToList();
    }

    public async Task RemoveFromWishlistAsync(Guid userId, Guid wishlistId)
    {
        var item =
            await _wishlistRepository.GetByIdAsync(wishlistId);

        if (item == null || item.UserId != userId)
            throw new NotFoundException("Wishlist item not found");

        await _wishlistRepository.DeleteAsync(item);
        await _wishlistRepository.SaveChangesAsync();
    }
}