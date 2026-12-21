namespace SupplementStore.Domain.Entities;

// One notification for one recipient. Audience says which inbox it belongs to:
// "customer" (shopper bell) or "admin" (admin bell).
public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Audience { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Link { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
