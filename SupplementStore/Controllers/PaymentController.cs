using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Payment;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(
        IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("create-order/{orderId}")]
    public async Task<IActionResult> CreateOrder(
        Guid orderId)
    {
        var response =
            await _paymentService.CreateOrderAsync(
                orderId,
                Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value));

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Payment order created successfully",
            Data = response
        });
    }

    [HttpPost("verify")]
    public async Task<IActionResult> VerifyPayment(
        VerifyPaymentRequest request)
    {
        await _paymentService
            .VerifyPaymentAsync(request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Payment verified successfully",
            Data = null
        });
    }
}