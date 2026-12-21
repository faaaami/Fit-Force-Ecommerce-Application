using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Wishlist;
using SupplementStore.Application.Interfaces.Services;
using System.Security.Claims;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(
        IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    [HttpPost]
    public async Task<IActionResult> Add(
        AddToWishlistRequest request)
    {
        var userId =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        await _wishlistService.AddToWishlistAsync(
            Guid.Parse(userId!),
            request.ProductId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Added to wishlist",
            Data = null
        });
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userId =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var result =
            await _wishlistService.GetAsync(
                Guid.Parse(userId!));

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Wishlist fetched successfully",
            Data = result
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(Guid id)
    {
        await _wishlistService.RemoveFromWishlistAsync(
            Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value),
            id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Removed from wishlist",
            Data = null
        });
    }
}