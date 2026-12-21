using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interfaces.Repositories;

public interface INotificationStore
{
    Task<List<Guid>> GetUserIdsByRolesAsync(string[] roles);
    Task AddNotificationsAsync(IReadOnlyCollection<Notification> items);
    Task<List<Notification>> GetRecentAsync(Guid userId, string audience, int take);
    Task<int> CountUnreadAsync(Guid userId, string audience);
    Task<Notification?> GetForUserAsync(Guid id, Guid userId);
    Task MarkAllReadAsync(Guid userId, string audience);
    Task SaveChangesAsync();

    Task AddAnnouncementAsync(Announcement announcement);
    Task<List<Announcement>> GetAnnouncementsAsync(int take);
}
