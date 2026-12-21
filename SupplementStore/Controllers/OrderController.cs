using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Orders;
using SupplementStore.Application.Interfaces.Services;
using System.Security.Claims;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(
        IOrderService orderService)
    {
        _orderService = orderService;
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    // POST: api/order/checkout
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
       CreateOrderRequest request)
    {
        // Errors (bad address, stock, empty cart) are mapped to 4xx by the exception middleware.
        var orderId =
            await _orderService.CheckoutAsync(
                GetUserId(),
                request.AddressId,
                request.ProductId,
                request.Quantity,
                request.CouponCode,
                request.PaymentMethod);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Order created successfully",
            Data = new
            {
                OrderId = orderId
            }
        });
    }

    // GET: api/order
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var userId =
            User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

        var orders =
            await _orderService.GetOrdersAsync(
                Guid.Parse(userId!));

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Orders fetched successfully",
            Data = orders
        });
    }

    // GET: api/order/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(Guid id)
    {
        var order =
            await _orderService.GetOrderByIdAsync(id, GetUserId());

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

    [HttpPost("{orderId}/cancel")]
    public async Task<IActionResult> CancelOrder(
        Guid orderId)
    {
        await _orderService
            .CancelOrderAsync(orderId, GetUserId());

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Order cancelled successfully",
            Data = null
        });
    }
}