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
        public Guid? ProductId { get; set; }  // ADD THIS
        public int Quantity { get; set; } = 1; // ADD THIS
    }
}
