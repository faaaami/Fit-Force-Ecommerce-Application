using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Cart;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(
        AddToCartRequest request)
    {
        var userId =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        await _cartService.AddToCartAsync(
            Guid.Parse(userId!),
            request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Added to cart successfully",
            Data = null
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var cart =
            await _cartService.GetCartAsync(
                Guid.Parse(userId!));

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Cart fetched successfully",
            Data = cart
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateQuantity(
        Guid id,
        UpdateCartQuantityRequest request)
    {
        await _cartService.UpdateQuantityAsync(
            Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value),
            id,
            request.Quantity);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Quantity updated successfully",
            Data = null
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(Guid id)
    {
        await _cartService.RemoveFromCartAsync(
            Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value),
            id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Item removed successfully",
            Data = null
        });
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> Clear()
    {
        var userId =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        await _cartService.ClearCartAsync(
            Guid.Parse(userId!));

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Cart cleared successfully",
            Data = null
        });
    }
}