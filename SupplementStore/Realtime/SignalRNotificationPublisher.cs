using Microsoft.AspNetCore.SignalR;
using SupplementStore.Application.DTOs.Realtime;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Constants;
using SupplementStore.Domain.Entities;

namespace SupplementStore.API.Realtime;

// Saves each notification to its recipients' inboxes, then pushes it to open browsers.
public class SignalRNotificationPublisher : INotificationPublisher
{
    private const string Method = "notification";

    private static readonly string[] AdminRoles = { Roles.Admin, Roles.SuperAdmin };
    private static readonly string[] CustomerRoles = { Roles.User };

    private readonly IHubContext<NotificationHub> _hub;
    private readonly INotificationStore _store;
    private readonly ILogger<SignalRNotificationPublisher> _logger;

    public SignalRNotificationPublisher(
        IHubContext<NotificationHub> hub,
        INotificationStore store,
        ILogger<SignalRNotificationPublisher> logger)
    {
        _hub = hub;
        _store = store;
        _logger = logger;
    }

    public async Task ToUserAsync(Guid userId, RealtimeEvent evt)
    {
        await SaveAsync(new[] { userId }, NotificationAudiences.Customer, evt);
        await PushAsync(NotificationHub.UserGroup(userId.ToString()), NotificationAudiences.Customer, evt);
    }

    public async Task ToAdminsAsync(RealtimeEvent evt)
    {
        var admins = await LoadRecipientsAsync(AdminRoles);
        await SaveAsync(admins, NotificationAudiences.Admin, evt);
        await PushAsync(NotificationHub.AdminGroup, NotificationAudiences.Admin, evt);
    }

    public async Task<int> ToCustomersAsync(RealtimeEvent evt)
    {
        var customers = await LoadRecipientsAsync(CustomerRoles);
        await SaveAsync(customers, NotificationAudiences.Customer, evt);
        await PushAsync(NotificationHub.CustomerGroup, NotificationAudiences.Customer, evt);
        return customers.Count;
    }

    private async Task<List<Guid>> LoadRecipientsAsync(string[] roles)
    {
        try
        {
            return await _store.GetUserIdsByRolesAsync(roles);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load notification recipients");
            return new List<Guid>();
        }
    }

    private async Task SaveAsync(IEnumerable<Guid> userIds, string audience, RealtimeEvent evt)
    {
        try
        {
            var items = userIds.Select(id => new Notification
            {
                Id = Guid.NewGuid(),
                UserId = id,
                Audience = audience,
                Type = evt.Type,
                Title = evt.Title,
                Message = evt.Message,
                Link = LinkFor(evt, audience),
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            if (items.Count > 0)
                await _store.AddNotificationsAsync(items);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not save notification {Type}", evt.Type);
        }
    }

    private async Task PushAsync(string group, string audience, RealtimeEvent evt)
    {
        try
        {
            await _hub.Clients.Group(group).SendAsync(Method, new
            {
                type = evt.Type,
                audience,
                title = evt.Title,
                message = evt.Message,
                link = LinkFor(evt, audience),
                data = evt.Data,
                createdAt = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not send realtime {Type} to {Group}", evt.Type, group);
        }
    }

    // Where a notification takes the person when they click it.
    private static string? LinkFor(RealtimeEvent evt, string audience)
    {
        var data = evt.Data;
        string? Prop(string name) => data?.GetType().GetProperty(name)?.GetValue(data)?.ToString();

        if (evt.Type == "announcement") return Prop("link");

        var orderId = Prop("orderId");

        if (audience == NotificationAudiences.Customer)
            return orderId != null ? $"/orderdetails/{orderId}" : null;

        if (evt.Type.StartsWith("order.") || evt.Type.StartsWith("payment."))
            return "/admin/orders";
        if (evt.Type == "review.created") return "/admin/reviews";
        if (evt.Type == "contact.received") return "/admin/messages";
        return null;
    }
}
