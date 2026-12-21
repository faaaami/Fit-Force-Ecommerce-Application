using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Notifications;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Constants;
using SupplementStore.Domain.Entities;

namespace SupplementStore.API.Controllers;

[ApiController]
[Authorize]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _notifications;

    public NotificationController(INotificationService notifications)
    {
        _notifications = notifications;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ===== Shopper inbox =====

    [HttpGet("api/notifications")]
    public async Task<IActionResult> GetMine()
    {
        var data = await _notifications.GetInboxAsync(CurrentUserId, NotificationAudiences.Customer);
        return Ok(new ApiResponse<NotificationInboxResponse> { Success = true, Data = data });
    }

    [HttpPut("api/notifications/{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id)
    {
        await _notifications.MarkReadAsync(CurrentUserId, NotificationAudiences.Customer, id);
        return Ok(new ApiResponse<object> { Success = true, Message = "Marked as read" });
    }

    [HttpPut("api/notifications/read-all")]
    public async Task<IActionResult> MarkAllRead()
    {
        await _notifications.MarkAllReadAsync(CurrentUserId, NotificationAudiences.Customer);
        return Ok(new ApiResponse<object> { Success = true, Message = "All marked as read" });
    }

    // ===== Admin inbox and broadcasts =====

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpGet("api/admin/notifications")]
    public async Task<IActionResult> GetAdminInbox()
    {
        var data = await _notifications.GetInboxAsync(CurrentUserId, NotificationAudiences.Admin);
        return Ok(new ApiResponse<NotificationInboxResponse> { Success = true, Data = data });
    }

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPut("api/admin/notifications/{id:guid}/read")]
    public async Task<IActionResult> MarkAdminRead(Guid id)
    {
        await _notifications.MarkReadAsync(CurrentUserId, NotificationAudiences.Admin, id);
        return Ok(new ApiResponse<object> { Success = true, Message = "Marked as read" });
    }

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPut("api/admin/notifications/read-all")]
    public async Task<IActionResult> MarkAllAdminRead()
    {
        await _notifications.MarkAllReadAsync(CurrentUserId, NotificationAudiences.Admin);
        return Ok(new ApiResponse<object> { Success = true, Message = "All marked as read" });
    }

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpGet("api/admin/notifications/broadcasts")]
    public async Task<IActionResult> GetBroadcasts()
    {
        var data = await _notifications.GetBroadcastOverviewAsync();
        return Ok(new ApiResponse<BroadcastOverviewResponse> { Success = true, Data = data });
    }

    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPost("api/admin/notifications/broadcasts")]
    public async Task<IActionResult> Broadcast([FromBody] BroadcastRequest request)
    {
        var sentBy = User.FindFirstValue(ClaimTypes.Name) ?? "Admin";
        var data = await _notifications.BroadcastAsync(request, sentBy);
        return Ok(new ApiResponse<AnnouncementDto>
        {
            Success = true,
            Message = $"Sent to {data.RecipientCount} customers",
            Data = data
        });
    }
}
