using Microsoft.Extensions.Configuration;
using Razorpay.Api;
using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.DTOs.Payment;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace SupplementStore.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IProductRepository _productRepository;

    private readonly string _key;
    private readonly string _secret;

    public PaymentService(
      IOrderRepository orderRepository,
      IPaymentRepository paymentRepository,
      IProductRepository productRepository,
      IConfiguration configuration)
    {
        _orderRepository = orderRepository;
        _paymentRepository = paymentRepository;
        _productRepository = productRepository;

        _key = configuration["Razorpay:Key"] ?? string.Empty;
        _secret = configuration["Razorpay:Secret"] ?? string.Empty;
    }

    // Without the secret, the signature check would use an empty HMAC key,
    // so refuse to run payment operations until Razorpay is configured.
    private void EnsureRazorpayConfigured()
    {
        if (string.IsNullOrWhiteSpace(_key) || string.IsNullOrWhiteSpace(_secret))
            throw new InvalidOperationException(
                "Razorpay is not configured. Set Razorpay:Key and Razorpay:Secret.");
    }

    public async Task<CreatePaymentResponse> CreateOrderAsync(Guid orderId, Guid userId)
    {
        var order =
            await _orderRepository.GetOrderByIdAsync(orderId);

        if (order == null || order.UserId != userId)
            throw new NotFoundException("Order not found");

        if (order.PaymentMethod != PaymentMethods.Online)
            throw new BadRequestException("This is a cash on delivery order");

        if (order.Status != OrderStatuses.Pending || order.PaidAt.HasValue)
            throw new BadRequestException("This order can't be paid for");

        EnsureRazorpayConfigured();

        RazorpayClient client =
            new RazorpayClient(_key, _secret);

        Dictionary<string, object> options =
            new()
            {
                { "amount", (int)(order.TotalPrice * 100) },
                { "currency", "INR" },
                { "receipt", order.Id.ToString() }
            };

        Razorpay.Api.Order razorpayOrder =
            client.Order.Create(options);

        var payment = new SupplementStore.Domain.Entities.Payment
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Amount = order.TotalPrice,
            Status = "Pending",
            RazorpayOrderId = razorpayOrder["id"].ToString()
        };

        await _paymentRepository.AddAsync(payment);
        await _paymentRepository.SaveChangesAsync();

        return new CreatePaymentResponse
        {
            RazorpayOrderId = razorpayOrder["id"].ToString(),
            Amount = order.TotalPrice,
            Key = _key
        };
    }

    public async Task VerifyPaymentAsync(
       VerifyPaymentRequest request)
    {
        EnsureRazorpayConfigured();

        var payment =
            await _paymentRepository
                .GetByRazorpayOrderIdAsync(
                    request.RazorpayOrderId);

        if (payment == null)
            throw new Exception("Payment not found");

        var payload =
            request.RazorpayOrderId +
            "|" +
            request.RazorpayPaymentId;

        using var hmac =
            new HMACSHA256(
                Encoding.UTF8.GetBytes(_secret));

        var hash =
            hmac.ComputeHash(
                Encoding.UTF8.GetBytes(payload));

        var generatedSignature =
            Convert.ToHexString(hash)
                .ToLower();

        if (generatedSignature !=
            request.RazorpaySignature)
        {
            throw new Exception(
                "Invalid payment signature");
        }

        payment.Status = "Paid";

        payment.RazorpayPaymentId =
            request.RazorpayPaymentId;

        var order =
            await _orderRepository
                .GetOrderByIdAsync(payment.OrderId);

        if (order == null)
            throw new Exception("Order not found");

        // Stock was already reserved when the order was placed (OrderService.CheckoutAsync).
        // If the order was cancelled while the customer was paying, keep it cancelled:
        // PaidAt marks it as needing a refund.
        order.PaidAt = DateTime.UtcNow;

        var paidNote = $"Online payment received ({request.RazorpayPaymentId})";

        if (order.Status == OrderStatuses.Pending)
        {
            order.History.Add(new OrderStatusHistory
            {
                OrderId = order.Id,
                FromStatus = order.Status,
                ToStatus = OrderStatuses.Paid,
                Note = paidNote,
                ChangedBy = "Payment"
            });
            order.Status = OrderStatuses.Paid;
        }
        else
        {
            order.History.Add(new OrderStatusHistory
            {
                OrderId = order.Id,
                FromStatus = order.Status,
                ToStatus = order.Status,
                Note = paidNote + " after the order was cancelled · refund needed",
                ChangedBy = "Payment"
            });
        }

        await _paymentRepository.SaveChangesAsync();
    }
}