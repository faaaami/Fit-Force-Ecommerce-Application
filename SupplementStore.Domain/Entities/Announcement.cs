namespace SupplementStore.Domain.Entities;

// A custom message an admin sent to every customer at once.
public class Announcement
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Link { get; set; }
    public string SentBy { get; set; } = string.Empty;
    public int RecipientCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
