namespace SupplementStore.Domain.Entities;

public static class CouponDiscountTypes
{
    public const string Percentage = "Percentage";
    public const string Fixed = "Fixed";
}

public static class CouponScopes
{
    public const string All = "All";
    public const string Category = "Category";
    public const string Product = "Product";
}

// A discount code managed from the admin panel.
// Times are UTC. Uses are counted from orders that aren't cancelled.
public class Coupon
{
    public Guid Id { get; set; }

    // Stored upper-case; unique.
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string DiscountType { get; set; } = CouponDiscountTypes.Percentage;

    // Percent (1–100) or rupees, depending on DiscountType.
    public decimal DiscountValue { get; set; }

    // Upper limit for percentage discounts (optional).
    public decimal? MaxDiscount { get; set; }

    // Order subtotal needed before the coupon applies (optional).
    public decimal? MinOrderAmount { get; set; }

    public string Scope { get; set; } = CouponScopes.All;
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();

    public DateTime? StartsAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    // Total uses across all customers (optional).
    public int? UsageLimit { get; set; }

    // Uses per customer (optional).
    public int? PerUserLimit { get; set; } = 1;

    public bool FirstOrderOnly { get; set; }

    // Listed under "Available offers" at checkout.
    public bool ShowInCheckout { get; set; } = true;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
