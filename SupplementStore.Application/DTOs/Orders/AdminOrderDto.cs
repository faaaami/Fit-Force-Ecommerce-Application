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

    public string PaymentMethod { get; set; } = string.Empty;
    public bool IsPaid { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CourierName { get; set; }
    public string? TrackingNumber { get; set; }

    // The only status the order may move to next (null when there is none),
    // whether it can be cancelled, and whether a cancelled order needs a refund.
    public string? NextStatus { get; set; }
    public bool AwaitingPayment { get; set; }
    public bool CanCancel { get; set; }
    public bool RefundNeeded { get; set; }

    public UserSnapshotDto UserSnapshot { get; set; } = new();
    public OrderAddressDto? Address { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public List<OrderHistoryDto> History { get; set; } = new();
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

public class OrderAddressDto
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string AddressLine { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
}

public class OrderHistoryDto
{
    public string? FromStatus { get; set; }
    public string ToStatus { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? CourierName { get; set; }
    public string? TrackingNumber { get; set; }
    public string? Note { get; set; }
}

public class CancelOrderRequest
{
    public string? Reason { get; set; }
}
