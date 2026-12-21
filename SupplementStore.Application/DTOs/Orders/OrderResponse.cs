using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.DTOs.Orders
{
    public class OrderResponse
    {
        public Guid Id { get; set; }

        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public string? CouponCode { get; set; }
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = string.Empty;

        public string PaymentMethod { get; set; } = string.Empty;
        public bool IsPaid { get; set; }
        public bool AwaitingPayment { get; set; }
        public bool CanCancel { get; set; }
        public bool RefundNeeded { get; set; }

        public DateTime? PaidAt { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? ShippedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        public string? CourierName { get; set; }
        public string? TrackingNumber { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<OrderItemResponse> Items { get; set; }
            = new();
    }
}
