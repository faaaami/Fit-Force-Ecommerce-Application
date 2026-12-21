using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SupplementStore.Domain.Constants;

namespace SupplementStore.API.Realtime;

// Customers join their own group and the customers group (for store-wide messages).
// Admins join their own group and the admins group.
[Authorize]
public class NotificationHub : Hub
{
    public const string AdminGroup = "admins";
    public const string CustomerGroup = "customers";

    public static string UserGroup(string userId) => $"user:{userId}";

    public override async Task OnConnectedAsync()
    {
        var user = Context.User;

        var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId))
            await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(userId));

        if (user?.IsInRole(Roles.Admin) == true || user?.IsInRole(Roles.SuperAdmin) == true)
            await Groups.AddToGroupAsync(Context.ConnectionId, AdminGroup);
        else
            await Groups.AddToGroupAsync(Context.ConnectionId, CustomerGroup);

        await base.OnConnectedAsync();
    }
}
