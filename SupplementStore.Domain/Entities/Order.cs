using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }
        // Link to the saved address. Null once that address is deleted.
        public Guid? AddressId { get; set; }

        public Address? Address { get; set; }

        // Copy of the delivery address taken at checkout, so the order keeps
        // its shipping details even if the saved address is changed or deleted.
        public string? ShipFullName { get; set; }
        public string? ShipPhoneNumber { get; set; }
        public string? ShipAddressLine { get; set; }
        public string? ShipCity { get; set; }
        public string? ShipState { get; set; }
        public string? ShipPostalCode { get; set; }

        // Items total before any coupon.
        public decimal Subtotal { get; set; }

        public decimal DiscountAmount { get; set; }

        // Kept as text so the order still shows the code if the coupon is deleted.
        public string? CouponCode { get; set; }
        public Guid? CouponId { get; set; }
        public Coupon? Coupon { get; set; }

        // Amount the customer pays: Subtotal - DiscountAmount.
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Pending";

        // "COD" or "Online"
        public string PaymentMethod { get; set; } = "COD";

        // Online: when Razorpay confirmed payment. COD: when delivered (cash collected).
        public DateTime? PaidAt { get; set; }

        public DateTime? ConfirmedAt { get; set; }
        public DateTime? ShippedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        public string? CourierName { get; set; }
        public string? TrackingNumber { get; set; }

        public List<OrderStatusHistory> History { get; set; } = new();


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public List<OrderItem> OrderItems { get; set; } = new();
    }
}
