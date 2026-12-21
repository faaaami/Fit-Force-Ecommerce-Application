using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Coupons;
using SupplementStore.Application.Interfaces.Services;
using System.Security.Claims;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api")]
public class CouponController : ControllerBase
{
    private readonly ICouponService _couponService;

    public CouponController(ICouponService couponService)
    {
        _couponService = couponService;
    }

    private Guid? CurrentUserId =>
        Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : null;

    private static ApiResponse<object> Wrap(string message, object? data = null) => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    // ===== Shopper =====

    // GET: api/coupons/offers
    [Authorize]
    [HttpGet("coupons/offers")]
    public async Task<IActionResult> Offers() =>
        Ok(Wrap("Offers fetched successfully", await _couponService.GetOffersAsync(CurrentUserId)));

    // POST: api/coupons/validate
    [Authorize]
    [HttpPost("coupons/validate")]
    public async Task<IActionResult> Validate(ValidateCouponRequest request) =>
        Ok(Wrap("Coupon applied", await _couponService.ValidateAsync(CurrentUserId!.Value, request)));

    // ===== Admin =====

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpGet("admin/coupons")]
    public async Task<IActionResult> GetAll() =>
        Ok(Wrap("Coupons fetched successfully", await _couponService.GetAllAsync()));

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPost("admin/coupons")]
    public async Task<IActionResult> Create(SaveCouponRequest request) =>
        Ok(Wrap("Coupon created", await _couponService.CreateAsync(request)));

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPut("admin/coupons/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, SaveCouponRequest request) =>
        Ok(Wrap("Coupon updated", await _couponService.UpdateAsync(id, request)));

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPut("admin/coupons/{id:guid}/status")]
    public async Task<IActionResult> SetActive(Guid id, SetCouponActiveRequest request)
    {
        await _couponService.SetActiveAsync(id, request.IsActive);
        return Ok(Wrap(request.IsActive ? "Coupon activated" : "Coupon deactivated"));
    }

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpDelete("admin/coupons/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _couponService.DeleteAsync(id);
        return Ok(Wrap("Coupon deleted"));
    }
}
