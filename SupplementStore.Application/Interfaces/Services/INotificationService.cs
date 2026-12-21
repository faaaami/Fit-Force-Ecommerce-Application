using SupplementStore.Application.DTOs.Notifications;

namespace SupplementStore.Application.Interfaces.Services;

public interface INotificationService
{
    Task<NotificationInboxResponse> GetInboxAsync(Guid userId, string audience);
    Task MarkReadAsync(Guid userId, string audience, Guid id);
    Task MarkAllReadAsync(Guid userId, string audience);

    Task<BroadcastOverviewResponse> GetBroadcastOverviewAsync();
    Task<AnnouncementDto> BroadcastAsync(BroadcastRequest request, string sentBy);
}
