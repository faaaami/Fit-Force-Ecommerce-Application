using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.DTOs.Cart
{
    public class AddToCartRequest
    {
        public Guid ProductId { get; set; }

        public int Quantity { get; set; }
    }
}
