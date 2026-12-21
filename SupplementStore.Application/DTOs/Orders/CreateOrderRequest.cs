using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.DTOs.Orders
{
    public class CreateOrderRequest
    {
        public Guid AddressId { get; set; }
        // Set for Buy now; otherwise the whole cart is ordered.
        public Guid? ProductId { get; set; }
        public int Quantity { get; set; } = 1;

        public string? CouponCode { get; set; }

        // "COD" (default) or "Online"
        public string? PaymentMethod { get; set; }
    }
}
