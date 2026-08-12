using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.DTOs.Payment
{
    public class CreatePaymentResponse
    {
        public string RazorpayOrderId { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Key { get; set; } = string.Empty;
    }
}
