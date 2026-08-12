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

    // POST: api/order/checkout
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
       CreateOrderRequest request)
    {
        try
        {
            Console.WriteLine($"AddressId: {request.AddressId}");
            Console.WriteLine($"ProductId: {request.ProductId}");
            Console.WriteLine($"Quantity: {request.Quantity}");

            var userId =
                User.FindFirst(
                    ClaimTypes.NameIdentifier)?.Value;

            var orderId =
                await _orderService.CheckoutAsync(
                    Guid.Parse(userId!),
                    request.AddressId,
                    request.ProductId,
                    request.Quantity);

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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, ex.Message);
        }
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
            await _orderService.GetOrderByIdAsync(id);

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
            .CancelOrderAsync(orderId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Order cancelled successfully",
            Data = null
        });
    }
}