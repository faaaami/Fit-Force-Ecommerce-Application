using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Admin;
using SupplementStore.Application.DTOs.Orders;
using SupplementStore.Domain.Entities;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class AdminController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IUserService _userService;
    private readonly IDashboardService _dashboardService;
    private readonly IContactService _contactService;

    public AdminController(
        IOrderService orderService,
        IUserService userService,
        IDashboardService dashboardService,
        IContactService contactService)
    {
        _orderService = orderService;
        _userService = userService;
        _dashboardService = dashboardService;
        _contactService = contactService;
    }

    private static AdminUserDto ToAdminUser(User u) => new()
    {
        Id = u.Id,
        FirstName = u.FirstName,
        LastName = u.LastName,
        Email = u.Email,
        Role = u.Role,
        IsBlocked = u.IsBlocked,
        CreatedAt = DateTime.SpecifyKind(u.CreatedAt, DateTimeKind.Utc)
    };

    // ======================
    // DASHBOARD
    // ======================

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var stats = await _dashboardService.GetStatsAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Dashboard data fetched successfully",
            Data = stats
        });
    }

    // ======================
    // ORDERS
    // ======================

    [HttpGet("orders")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Orders fetched successfully",
            Data = orders
        });
    }

    [HttpGet("orders/{orderId}")]
    public async Task<IActionResult> GetOrderById(Guid orderId)
    {
        var order = await _orderService.GetAdminOrderAsync(orderId);

        if (order == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Order not found",
                Data = null
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Order fetched successfully",
            Data = order
        });
    }

    // Name and email of the signed-in admin, for the order history.
    private string AdminName()
    {
        var name = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        return string.IsNullOrWhiteSpace(name) ? (email ?? "Admin") : $"{name} ({email})";
    }

    // PUT: api/admin/orders/{id}/status
    // Body: { status, courierName?, trackingNumber?, note? }
    // Orders move one step at a time; Shipped needs courier and tracking number.
    // ?status= in the query string is still accepted for older clients.
    [HttpPut("orders/{orderId}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid orderId,
        [FromBody] UpdateOrderStatusRequest? request,
        [FromQuery] string? status)
    {
        request ??= new UpdateOrderStatusRequest();
        if (string.IsNullOrWhiteSpace(request.Status)) request.Status = status ?? "";

        var order = await _orderService.UpdateOrderStatusAsync(orderId, request, AdminName());

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = $"Order marked as {order.Status}",
            Data = order
        });
    }

    // PUT: api/admin/orders/{id}/cancel   Body (optional): { reason }
    [HttpPut("orders/{orderId}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid orderId, [FromBody] CancelOrderRequest? request)
    {
        var order = await _orderService.AdminCancelOrderAsync(orderId, request?.Reason, AdminName());

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = order.RefundNeeded
                ? "Order cancelled. It was paid online: refund the customer in Razorpay."
                : "Order cancelled",
            Data = order
        });
    }

    // ======================
    // USERS
    // ======================

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Users fetched successfully",
            Data = users.Select(ToAdminUser).ToList()
        });
    }

    [HttpGet("users/{id}")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var user = await _userService.GetUserByIdAsync(id);

        if (user == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "User not found",
                Data = null
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "User fetched successfully",
            Data = ToAdminUser(user)
        });
    }

    // ======================
    // SUPER ADMIN ONLY
    // ======================

    [Authorize(Roles = "SuperAdmin")]
    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> ChangeRole(
        Guid id,
        [FromQuery] string role)
    {
        await _userService.ChangeRoleAsync(id, role);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Role updated successfully",
            Data = null
        });
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpPut("users/{id}/block")]
    public async Task<IActionResult> BlockUser(Guid id)
    {
        await _userService.BlockUserAsync(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "User blocked successfully",
            Data = null
        });
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpPut("users/{id}/unblock")]
    public async Task<IActionResult> UnblockUser(Guid id)
    {
        await _userService.UnblockUserAsync(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "User unblocked successfully",
            Data = null
        });
    }

    // ======================
    // CONTACT MESSAGES
    // ======================

    [HttpGet("contact-messages")]
    public async Task<IActionResult> GetContactMessages()
    {
        var messages =
            await _contactService.GetAllMessagesAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Contact messages fetched successfully",
            Data = messages
        });
    }

    public IActionResult Adddd()
    {
        return Ok("hello");
    }
}