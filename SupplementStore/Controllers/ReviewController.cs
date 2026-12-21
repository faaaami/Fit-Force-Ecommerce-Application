using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Reviews;
using SupplementStore.Application.Interfaces.Services;
using System.Security.Claims;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api")]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    private Guid? CurrentUserId =>
        Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : null;

    // GET: api/product/{productId}/reviews?sort=recent|highest|lowest
    // Public. A signed-in customer also gets their own review and whether they may review.
    [AllowAnonymous]
    [HttpGet("product/{productId:guid}/reviews")]
    public async Task<IActionResult> GetForProduct(Guid productId, [FromQuery] string? sort)
    {
        var result = await _reviewService.GetForProductAsync(productId, CurrentUserId, sort);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Reviews fetched successfully",
            Data = result
        });
    }

    // POST: api/product/{productId}/reviews  (creates or updates your review)
    [Authorize]
    [HttpPost("product/{productId:guid}/reviews")]
    public async Task<IActionResult> Upsert(Guid productId, CreateReviewRequest request)
    {
        var review = await _reviewService.UpsertAsync(CurrentUserId!.Value, productId, request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Thanks for your review",
            Data = review
        });
    }

    // DELETE: api/reviews/{id}  (your own review)
    [Authorize]
    [HttpDelete("reviews/{id:guid}")]
    public async Task<IActionResult> DeleteOwn(Guid id)
    {
        await _reviewService.DeleteOwnAsync(CurrentUserId!.Value, id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Review deleted",
            Data = null
        });
    }

    // GET: api/admin/reviews
    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpGet("admin/reviews")]
    public async Task<IActionResult> GetAll()
    {
        var reviews = await _reviewService.GetAllAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Reviews fetched successfully",
            Data = reviews
        });
    }

    // DELETE: api/admin/reviews/{id}
    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpDelete("admin/reviews/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _reviewService.DeleteAsync(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Review deleted",
            Data = null
        });
    }
}
