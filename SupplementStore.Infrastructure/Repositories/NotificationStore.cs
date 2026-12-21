using Microsoft.EntityFrameworkCore;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Domain.Entities;
using SupplementStore.Infrastructure.Persistence;

namespace SupplementStore.Infrastructure.Repositories;

public class NotificationStore : INotificationStore
{
    private readonly AppDbContext _context;

    public NotificationStore(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Guid>> GetUserIdsByRolesAsync(string[] roles)
    {
        return await _context.Users
            .Where(u => roles.Contains(u.Role))
            .Select(u => u.Id)
            .ToListAsync();
    }

    public async Task AddNotificationsAsync(IReadOnlyCollection<Notification> items)
    {
        await _context.Notifications.AddRangeAsync(items);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Notification>> GetRecentAsync(Guid userId, string audience, int take)
    {
        return await _context.Notifications
            .Where(n => n.UserId == userId && n.Audience == audience)
            .OrderByDescending(n => n.CreatedAt)
            .Take(take)
            .ToListAsync();
    }

    public async Task<int> CountUnreadAsync(Guid userId, string audience)
    {
        return await _context.Notifications
            .CountAsync(n => n.UserId == userId && n.Audience == audience && !n.IsRead);
    }

    public async Task<Notification?> GetForUserAsync(Guid id, Guid userId)
    {
        return await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
    }

    public async Task MarkAllReadAsync(Guid userId, string audience)
    {
        await _context.Notifications
            .Where(n => n.UserId == userId && n.Audience == audience && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task AddAnnouncementAsync(Announcement announcement)
    {
        await _context.Announcements.AddAsync(announcement);
    }

    public async Task<List<Announcement>> GetAnnouncementsAsync(int take)
    {
        return await _context.Announcements
            .OrderByDescending(a => a.CreatedAt)
            .Take(take)
            .ToListAsync();
    }
}
