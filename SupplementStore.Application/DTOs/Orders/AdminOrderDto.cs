namespace SupplementStore.Application.DTOs.Orders;

public class AdminOrderDto
{
    public Guid Id { get; set; }

    public string Status { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public string? CouponCode { get; set; }
    public decimal Total { get; set; }

    public DateTime CreatedAt { get; set; }

    public UserSnapshotDto UserSnapshot { get; set; } = new();

    public List<OrderItemDto> Items { get; set; } = new();
}

public class UserSnapshotDto
{
    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}

public class OrderItemDto
{
    public string Name { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public string Image { get; set; } = string.Empty;
}