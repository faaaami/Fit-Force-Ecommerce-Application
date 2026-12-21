namespace SupplementStore.Domain.Entities;

// One row per status change, for the admin audit trail and customer timeline.
public class OrderStatusHistory
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }
    public Order? Order { get; set; }

    public string? FromStatus { get; set; }
    public string ToStatus { get; set; } = string.Empty;

    public string? Note { get; set; }

    // "Customer", "Payment", or the admin's name and email
    public string ChangedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
