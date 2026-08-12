using SupplementStore.Application.DTOs.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<CreatePaymentResponse> CreateOrderAsync(Guid orderId);
        Task VerifyPaymentAsync(VerifyPaymentRequest request);
    }
}
