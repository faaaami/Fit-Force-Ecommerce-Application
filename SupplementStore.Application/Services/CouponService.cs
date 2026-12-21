using System.Globalization;
using System.Text.RegularExpressions;
using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.DTOs.Coupons;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class CouponService : ICouponService
{
    private static readonly Regex CodePattern = new("^[A-Z0-9_-]{3,30}$", RegexOptions.Compiled);
    private static readonly CultureInfo India = new("en-IN");

    private readonly ICouponRepository _couponRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CouponService(
        ICouponRepository couponRepository,
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _couponRepository = couponRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    private static string Rupees(decimal amount) =>
        "₹" + amount.ToString("#,##0", India);

    private static DateTime? AsUtc(DateTime? value) =>
        value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : null;

    private static string Normalize(string? code) =>
        (code ?? "").Trim().ToUpperInvariant();

    private static bool Covers(Coupon c, CouponLine line) => c.Scope switch
    {
        CouponScopes.Product => c.Products.Any(p => p.Id == line.ProductId),
        CouponScopes.Category => c.Categories.Any(x => x.Id == line.CategoryId),
        _ => true
    };

    private static decimal Calculate(Coupon c, decimal eligible)
    {
        var discount = c.DiscountType == CouponDiscountTypes.Percentage
            ? Math.Floor(eligible * c.DiscountValue / 100m)
            : c.DiscountValue;

        if (c.MaxDiscount.HasValue)
            discount = Math.Min(discount, c.MaxDiscount.Value);

        return Math.Max(0, Math.Min(discount, eligible));
    }

    // ======================
    // PRICING
    // ======================
    public async Task<CouponQuote> QuoteAsync(Guid userId, string code, List<CouponLine> lines)
    {
        var coupon = await _couponRepository.GetByCodeAsync(Normalize(code));

        if (coupon == null || !coupon.IsActive)
            throw new BadRequestException("This coupon code isn't valid");

        var now = DateTime.UtcNow;

        if (coupon.StartsAt.HasValue && coupon.StartsAt.Value > now)
            throw new BadRequestException("This coupon isn't active yet");

        if (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value < now)
            throw new BadRequestException("This coupon has expired");

        if (coupon.UsageLimit.HasValue &&
            await _couponRepository.CountUsesAsync(coupon.Id) >= coupon.UsageLimit.Value)
            throw new BadRequestException("This coupon has reached its usage limit");

        if (coupon.PerUserLimit.HasValue &&
            await _couponRepository.CountUserUsesAsync(coupon.Id, userId) >= coupon.PerUserLimit.Value)
            throw new BadRequestException(coupon.PerUserLimit.Value == 1
                ? "You've already used this coupon"
                : $"You've already used this coupon {coupon.PerUserLimit.Value} times");

        if (coupon.FirstOrderOnly && await _couponRepository.UserHasOrdersAsync(userId))
            throw new BadRequestException("This coupon is only for your first order");

        var subtotal = lines.Sum(l => l.Price * l.Quantity);

        if (coupon.MinOrderAmount.HasValue && subtotal < coupon.MinOrderAmount.Value)
            throw new BadRequestException(
                $"Add items worth {Rupees(coupon.MinOrderAmount.Value - subtotal)} more to use this coupon " +
                $"(minimum order {Rupees(coupon.MinOrderAmount.Value)})");

        var eligible = lines.Where(l => Covers(coupon, l)).Sum(l => l.Price * l.Quantity);

        if (eligible <= 0)
            throw new BadRequestException("This coupon doesn't apply to the items in your order");

        var discount = Calculate(coupon, eligible);

        return new CouponQuote(coupon, subtotal, eligible, discount);
    }

    public async Task<CouponQuoteDto> ValidateAsync(Guid userId, ValidateCouponRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
            throw new BadRequestException("Enter a coupon code");

        List<CouponLine> lines;

        if (request.ProductId.HasValue)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId.Value);

            if (product == null || product.IsDeleted)
                throw new NotFoundException("Product not found");

            lines = new()
            {
                new CouponLine
                {
                    ProductId = product.Id,
                    CategoryId = product.CategoryId,
                    Price = product.Price,
                    Quantity = Math.Max(1, request.Quantity)
                }
            };
        }
        else
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (!cart.Any())
                throw new BadRequestException("Your cart is empty");

            lines = cart
                .Where(i => i.Product != null)
                .Select(i => new CouponLine
                {
                    ProductId = i.ProductId,
                    CategoryId = i.Product!.CategoryId,
                    Price = i.Product.Price,
                    Quantity = i.Quantity
                })
                .ToList();
        }

        var quote = await QuoteAsync(userId, request.Code, lines);

        return new CouponQuoteDto
        {
            Code = quote.Coupon.Code,
            Description = quote.Coupon.Description,
            Subtotal = quote.Subtotal,
            EligibleSubtotal = quote.EligibleSubtotal,
            Discount = quote.Discount,
            Total = quote.Subtotal - quote.Discount
        };
    }

    public async Task<List<CouponOfferDto>> GetOffersAsync(Guid? userId)
    {
        var now = DateTime.UtcNow;
        var usage = await _couponRepository.GetUsageAsync();
        var hasOrders = userId.HasValue && await _couponRepository.UserHasOrdersAsync(userId.Value);

        var offers = new List<CouponOfferDto>();

        foreach (var c in await _couponRepository.GetAllAsync())
        {
            if (!c.IsActive || !c.ShowInCheckout) continue;
            if (c.StartsAt.HasValue && c.StartsAt.Value > now) continue;
            if (c.ExpiresAt.HasValue && c.ExpiresAt.Value < now) continue;
            if (c.UsageLimit.HasValue && usage.TryGetValue(c.Id, out var u) && u.Uses >= c.UsageLimit.Value) continue;
            if (c.FirstOrderOnly && hasOrders) continue;

            if (userId.HasValue && c.PerUserLimit.HasValue &&
                await _couponRepository.CountUserUsesAsync(c.Id, userId.Value) >= c.PerUserLimit.Value)
                continue;

            offers.Add(new CouponOfferDto
            {
                Code = c.Code,
                Description = c.Description,
                DiscountType = c.DiscountType,
                DiscountValue = c.DiscountValue,
                MaxDiscount = c.MaxDiscount,
                MinOrderAmount = c.MinOrderAmount,
                Scope = c.Scope,
                AppliesTo = c.Scope == CouponScopes.Product
                    ? c.Products.Select(p => p.Name).ToList()
                    : c.Categories.Select(x => x.Name).ToList(),
                FirstOrderOnly = c.FirstOrderOnly,
                ExpiresAt = AsUtc(c.ExpiresAt)
            });
        }

        return offers;
    }

    // ======================
    // ADMIN
    // ======================
    private static string StateOf(Coupon c, int uses)
    {
        var now = DateTime.UtcNow;
        if (!c.IsActive) return "Inactive";
        if (c.ExpiresAt.HasValue && c.ExpiresAt.Value < now) return "Expired";
        if (c.StartsAt.HasValue && c.StartsAt.Value > now) return "Scheduled";
        if (c.UsageLimit.HasValue && uses >= c.UsageLimit.Value) return "Used up";
        return "Active";
    }

    private static AdminCouponDto ToAdmin(Coupon c, (int Uses, decimal Discount) usage) => new()
    {
        Id = c.Id,
        Code = c.Code,
        Description = c.Description,
        DiscountType = c.DiscountType,
        DiscountValue = c.DiscountValue,
        MaxDiscount = c.MaxDiscount,
        MinOrderAmount = c.MinOrderAmount,
        Scope = c.Scope,
        Products = c.Products.Select(p => new CouponTargetDto { Id = p.Id, Name = p.Name }).ToList(),
        Categories = c.Categories.Select(x => new CouponTargetDto { Id = x.Id, Name = x.Name }).ToList(),
        StartsAt = AsUtc(c.StartsAt),
        ExpiresAt = AsUtc(c.ExpiresAt),
        UsageLimit = c.UsageLimit,
        PerUserLimit = c.PerUserLimit,
        FirstOrderOnly = c.FirstOrderOnly,
        ShowInCheckout = c.ShowInCheckout,
        IsActive = c.IsActive,
        TimesUsed = usage.Uses,
        TotalDiscountGiven = usage.Discount,
        State = StateOf(c, usage.Uses),
        CreatedAt = DateTime.SpecifyKind(c.CreatedAt, DateTimeKind.Utc)
    };

    public async Task<List<AdminCouponDto>> GetAllAsync()
    {
        var usage = await _couponRepository.GetUsageAsync();
        var coupons = await _couponRepository.GetAllAsync();

        return coupons
            .Select(c => ToAdmin(c, usage.TryGetValue(c.Id, out var u) ? u : (0, 0m)))
            .ToList();
    }

    private async Task ApplyAsync(Coupon coupon, SaveCouponRequest r)
    {
        var code = Normalize(r.Code);

        if (!CodePattern.IsMatch(code))
            throw new BadRequestException("Code must be 3–30 characters: letters, numbers, - or _");

        if (await _couponRepository.CodeExistsAsync(code, coupon.Id == Guid.Empty ? null : coupon.Id))
            throw new BadRequestException($"A coupon with the code {code} already exists");

        if (r.DiscountType != CouponDiscountTypes.Percentage && r.DiscountType != CouponDiscountTypes.Fixed)
            throw new BadRequestException("Discount type must be Percentage or Fixed");

        if (r.DiscountValue <= 0)
            throw new BadRequestException("Discount must be more than 0");

        if (r.DiscountType == CouponDiscountTypes.Percentage && r.DiscountValue > 100)
            throw new BadRequestException("A percentage discount can't be more than 100%");

        if (r.MaxDiscount.HasValue && r.MaxDiscount.Value <= 0)
            throw new BadRequestException("Maximum discount must be more than 0");

        if (r.MinOrderAmount.HasValue && r.MinOrderAmount.Value < 0)
            throw new BadRequestException("Minimum order value can't be negative");

        if (r.UsageLimit.HasValue && r.UsageLimit.Value < 1)
            throw new BadRequestException("Total usage limit must be at least 1");

        if (r.PerUserLimit.HasValue && r.PerUserLimit.Value < 1)
            throw new BadRequestException("Uses per customer must be at least 1");

        if (r.StartsAt.HasValue && r.ExpiresAt.HasValue && r.ExpiresAt.Value <= r.StartsAt.Value)
            throw new BadRequestException("End date must be after the start date");

        var products = new List<Product>();
        var categories = new List<Category>();

        switch (r.Scope)
        {
            case CouponScopes.All:
                break;

            case CouponScopes.Product:
                products = await _couponRepository.GetProductsAsync(r.ProductIds);
                if (products.Count == 0)
                    throw new BadRequestException("Choose at least one product");
                break;

            case CouponScopes.Category:
                categories = await _couponRepository.GetCategoriesAsync(r.CategoryIds);
                if (categories.Count == 0)
                    throw new BadRequestException("Choose at least one category");
                break;

            default:
                throw new BadRequestException("Applies to must be All, Category or Product");
        }

        coupon.Code = code;
        coupon.Description = (r.Description ?? "").Trim();
        coupon.DiscountType = r.DiscountType;
        coupon.DiscountValue = r.DiscountValue;
        coupon.MaxDiscount = r.DiscountType == CouponDiscountTypes.Percentage ? r.MaxDiscount : null;
        coupon.MinOrderAmount = r.MinOrderAmount is > 0 ? r.MinOrderAmount : null;
        coupon.Scope = r.Scope;
        coupon.StartsAt = r.StartsAt?.ToUniversalTime();
        coupon.ExpiresAt = r.ExpiresAt?.ToUniversalTime();
        coupon.UsageLimit = r.UsageLimit;
        coupon.PerUserLimit = r.PerUserLimit;
        coupon.FirstOrderOnly = r.FirstOrderOnly;
        coupon.ShowInCheckout = r.ShowInCheckout;
        coupon.IsActive = r.IsActive;

        coupon.Products.Clear();
        coupon.Products.AddRange(products);
        coupon.Categories.Clear();
        coupon.Categories.AddRange(categories);
    }

    private async Task<AdminCouponDto> LoadAdminAsync(Guid id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Coupon not found");
        var usage = await _couponRepository.GetUsageAsync();

        return ToAdmin(coupon, usage.TryGetValue(id, out var u) ? u : (0, 0m));
    }

    public async Task<AdminCouponDto> CreateAsync(SaveCouponRequest request)
    {
        var coupon = new Coupon();
        await ApplyAsync(coupon, request);
        coupon.Id = Guid.NewGuid();
        coupon.CreatedAt = DateTime.UtcNow;

        await _couponRepository.AddAsync(coupon);
        await _couponRepository.SaveChangesAsync();

        return await LoadAdminAsync(coupon.Id);
    }

    public async Task<AdminCouponDto> UpdateAsync(Guid id, SaveCouponRequest request)
    {
        var coupon = await _couponRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Coupon not found");

        await ApplyAsync(coupon, request);
        coupon.UpdatedAt = DateTime.UtcNow;

        await _couponRepository.SaveChangesAsync();

        return await LoadAdminAsync(id);
    }

    public async Task SetActiveAsync(Guid id, bool isActive)
    {
        var coupon = await _couponRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Coupon not found");

        coupon.IsActive = isActive;
        coupon.UpdatedAt = DateTime.UtcNow;

        await _couponRepository.SaveChangesAsync();
    }

    // Past orders keep the code and discount; only the link to the coupon is cleared.
    public async Task DeleteAsync(Guid id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Coupon not found");

        _couponRepository.Remove(coupon);
        await _couponRepository.SaveChangesAsync();
    }
}
