namespace SupplementStore.Application.DTOs.Coupons;

// Admin create / update
public class SaveCouponRequest
{
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string DiscountType { get; set; } = "Percentage";
    public decimal DiscountValue { get; set; }
    public decimal? MaxDiscount { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public string Scope { get; set; } = "All";
    public List<Guid> ProductIds { get; set; } = new();
    public List<Guid> CategoryIds { get; set; } = new();
    public DateTime? StartsAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int? UsageLimit { get; set; }
    public int? PerUserLimit { get; set; }
    public bool FirstOrderOnly { get; set; }
    public bool ShowInCheckout { get; set; } = true;
    public bool IsActive { get; set; } = true;
}

public class SetCouponActiveRequest
{
    public bool IsActive { get; set; }
}

public class CouponTargetDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class AdminCouponDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DiscountType { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public decimal? MaxDiscount { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public string Scope { get; set; } = string.Empty;
    public List<CouponTargetDto> Products { get; set; } = new();
    public List<CouponTargetDto> Categories { get; set; } = new();
    public DateTime? StartsAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int? UsageLimit { get; set; }
    public int? PerUserLimit { get; set; }
    public bool FirstOrderOnly { get; set; }
    public bool ShowInCheckout { get; set; }
    public bool IsActive { get; set; }

    // Orders (not cancelled) that used this coupon, and the total discount given.
    public int TimesUsed { get; set; }
    public decimal TotalDiscountGiven { get; set; }

    // Active, Scheduled, Expired, Used up or Inactive
    public string State { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

// Shown to shoppers at checkout
public class CouponOfferDto
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DiscountType { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public decimal? MaxDiscount { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public string Scope { get; set; } = string.Empty;
    public List<string> AppliesTo { get; set; } = new();
    public bool FirstOrderOnly { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

public class ValidateCouponRequest
{
    public string Code { get; set; } = string.Empty;

    // Set for Buy now; otherwise the cart is used.
    public Guid? ProductId { get; set; }
    public int Quantity { get; set; } = 1;
}

public class CouponQuoteDto
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal EligibleSubtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
}

// One order line used to price a coupon.
public class CouponLine
{
    public Guid ProductId { get; set; }
    public Guid CategoryId { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
