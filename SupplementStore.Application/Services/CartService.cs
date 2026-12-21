using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.DTOs.Cart;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task AddToCartAsync(
    Guid userId,
    AddToCartRequest request)
    {
        var product =
            await _productRepository.GetByIdAsync(
                request.ProductId);

        if (product == null)
            throw new Exception("Product not found");

        var existingItem =
            (await _cartRepository.GetByUserIdAsync(userId))
            .FirstOrDefault(x =>
                x.ProductId == request.ProductId);

        if (existingItem != null)
        {
            existingItem.Quantity += request.Quantity;

            await _cartRepository.SaveChangesAsync();

            return;
        }

        var cartItem = new CartItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ProductId = request.ProductId,
            Quantity = request.Quantity
        };

        await _cartRepository.AddAsync(cartItem);

        await _cartRepository.SaveChangesAsync();
    }

    public async Task<List<object>> GetCartAsync(
      Guid userId)
    {
        var items =
            await _cartRepository.GetByUserIdAsync(userId);

        return items
            .Select(i => new
            {
                Id = i.Id,
                ProductId = i.ProductId,

                Name = i.Product.Name,
                Description = i.Product.Description,
                Price = i.Product.Price,
                ImageUrl = i.Product.ImageUrl,

                Quantity = i.Quantity
            })
            .Cast<object>()
            .ToList();
    }
    public async Task UpdateQuantityAsync(
        Guid userId,
        Guid cartItemId,
        int quantity)
    {
        var cartItem =
            await _cartRepository.GetByIdAsync(cartItemId);

        if (cartItem == null || cartItem.UserId != userId)
            throw new NotFoundException("Cart item not found");

        if (quantity <= 0)
            throw new BadRequestException("Quantity must be greater than zero");

        cartItem.Quantity = quantity;

        await _cartRepository.SaveChangesAsync();
    }

    public async Task RemoveFromCartAsync(
        Guid userId,
        Guid cartItemId)
    {
        var cartItem =
            await _cartRepository.GetByIdAsync(cartItemId);

        if (cartItem == null || cartItem.UserId != userId)
            throw new NotFoundException("Cart item not found");

        await _cartRepository.DeleteAsync(cartItem);

        await _cartRepository.SaveChangesAsync();
    }

    public async Task ClearCartAsync(
        Guid userId)
    {
        var cartItems =
            await _cartRepository.GetByUserIdAsync(userId);

        await _cartRepository.DeleteRangeAsync(cartItems);

        await _cartRepository.SaveChangesAsync();
    }
}