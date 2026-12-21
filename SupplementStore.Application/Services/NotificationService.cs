using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.DTOs.Notifications;
using SupplementStore.Application.DTOs.Realtime;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Constants;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class NotificationService : INotificationService
{
    private const int InboxSize = 30;

    private readonly INotificationStore _store;
    private readonly INotificationPublisher _publisher;

    public NotificationService(INotificationStore store, INotificationPublisher publisher)
    {
        _store = store;
        _publisher = publisher;
    }

    public async Task<NotificationInboxResponse> GetInboxAsync(Guid userId, string audience)
    {
        var recent = await _store.GetRecentAsync(userId, audience, InboxSize);
        var unread = await _store.CountUnreadAsync(userId, audience);

        return new NotificationInboxResponse
        {
            UnreadCount = unread,
            Items = recent.Select(Map).ToList()
        };
    }

    public async Task MarkReadAsync(Guid userId, string audience, Guid id)
    {
        var notification = await _store.GetForUserAsync(id, userId)
            ?? throw new NotFoundException("Notification not found");

        if (notification.Audience != audience) throw new NotFoundException("Notification not found");

        notification.IsRead = true;
        await _store.SaveChangesAsync();
    }

    public Task MarkAllReadAsync(Guid userId, string audience) =>
        _store.MarkAllReadAsync(userId, audience);

    public async Task<BroadcastOverviewResponse> GetBroadcastOverviewAsync()
    {
        var customers = await _store.GetUserIdsByRolesAsync(new[] { Roles.User });
        var sent = await _store.GetAnnouncementsAsync(50);

        return new BroadcastOverviewResponse
        {
            CustomerCount = customers.Count,
            Items = sent.Select(MapAnnouncement).ToList()
        };
    }

    public async Task<AnnouncementDto> BroadcastAsync(BroadcastRequest request, string sentBy)
    {
        var title = request.Title.Trim();
        var message = request.Message.Trim();
        var link = string.IsNullOrWhiteSpace(request.Link) ? null : request.Link.Trim();

        if (string.IsNullOrEmpty(title)) throw new BadRequestException("Enter a title");
        if (string.IsNullOrEmpty(message)) throw new BadRequestException("Enter a message");
        if (link != null && !link.StartsWith('/')) throw new BadRequestException("The link must start with / (for example /products)");

        var evt = new RealtimeEvent("announcement", title, message, new { link });
        var recipients = await _publisher.ToCustomersAsync(evt);

        if (recipients == 0) throw new BadRequestException("There are no customers to send this to yet");

        var announcement = new Announcement
        {
            Id = Guid.NewGuid(),
            Title = title,
            Message = message,
            Link = link,
            SentBy = sentBy,
            RecipientCount = recipients,
            CreatedAt = DateTime.UtcNow
        };

        await _store.AddAnnouncementAsync(announcement);
        await _store.SaveChangesAsync();

        return MapAnnouncement(announcement);
    }

    private static NotificationDto Map(Notification n) => new()
    {
        Id = n.Id,
        Type = n.Type,
        Title = n.Title,
        Message = n.Message,
        Link = n.Link,
        IsRead = n.IsRead,
        CreatedAt = DateTime.SpecifyKind(n.CreatedAt, DateTimeKind.Utc)
    };

    private static AnnouncementDto MapAnnouncement(Announcement a) => new()
    {
        Id = a.Id,
        Title = a.Title,
        Message = a.Message,
        Link = a.Link,
        SentBy = a.SentBy,
        RecipientCount = a.RecipientCount,
        CreatedAt = DateTime.SpecifyKind(a.CreatedAt, DateTimeKind.Utc)
    };
}
