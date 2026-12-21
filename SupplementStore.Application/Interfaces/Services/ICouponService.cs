using SupplementStore.Application.DTOs.Coupons;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interfaces.Services;

public record CouponQuote(Coupon Coupon, decimal Subtotal, decimal EligibleSubtotal, decimal Discount);

public interface ICouponService
{
    // Checks every rule and prices the coupon for these order lines.
    // Throws BadRequestException with a customer-facing message when it can't be used.
    Task<CouponQuote> QuoteAsync(Guid userId, string code, List<CouponLine> lines);

    // Shopper: price a code against the cart, or a Buy now product.
    Task<CouponQuoteDto> ValidateAsync(Guid userId, ValidateCouponRequest request);

    // Shopper: coupons listed as offers at checkout.
    Task<List<CouponOfferDto>> GetOffersAsync(Guid? userId);

    // Admin
    Task<List<AdminCouponDto>> GetAllAsync();
    Task<AdminCouponDto> CreateAsync(SaveCouponRequest request);
    Task<AdminCouponDto> UpdateAsync(Guid id, SaveCouponRequest request);
    Task SetActiveAsync(Guid id, bool isActive);
    Task DeleteAsync(Guid id);
}
