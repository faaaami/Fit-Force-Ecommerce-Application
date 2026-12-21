using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Admin;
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
        var order = await _orderService.GetOrderByIdAsync(orderId);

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

    [HttpPut("orders/{orderId}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid orderId,
        [FromQuery] string status)
    {
        await _orderService.UpdateOrderStatusAsync(orderId, status);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Order status updated successfully",
            Data = null
        });
    }

    [HttpPut("orders/{orderId}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid orderId)
    {
        await _orderService.CancelOrderAsync(orderId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Order cancelled successfully",
            Data = null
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