using SupplementStore.Application.DTOs.Orders;

namespace SupplementStore.Application.Interfaces.Services
{
    public interface IOrderService
    {

        Task<List<object>> GetOrdersAsync(Guid userId);
        Task<Guid> CheckoutAsync(
            Guid userId,
            Guid addressId,
            Guid? productId,
            int quantity,
            string? couponCode = null);

        Task<List<AdminOrderDto>> GetAllOrdersAsync();

        // userId limits the lookup to that customer's orders; admins pass null.
        Task<OrderResponse?> GetOrderByIdAsync(Guid orderId, Guid? userId = null);

        Task UpdateOrderStatusAsync(
            Guid orderId,
            string status);

        Task CancelOrderAsync(Guid orderId, Guid? userId = null);
    }
}