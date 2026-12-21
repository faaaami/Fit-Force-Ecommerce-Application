using System.ComponentModel.DataAnnotations;

namespace SupplementStore.Application.DTOs.Notifications;

public class NotificationDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Link { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationInboxResponse
{
    public List<NotificationDto> Items { get; set; } = new();
    public int UnreadCount { get; set; }
}

public class BroadcastRequest
{
    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Message { get; set; } = string.Empty;

    // Optional in-app path such as "/products" or "/profile#orders".
    [MaxLength(300)]
    public string? Link { get; set; }
}

public class AnnouncementDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Link { get; set; }
    public string SentBy { get; set; } = string.Empty;
    public int RecipientCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BroadcastOverviewResponse
{
    public int CustomerCount { get; set; }
    public List<AnnouncementDto> Items { get; set; } = new();
}
