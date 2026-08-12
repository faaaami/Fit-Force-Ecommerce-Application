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
            int quantity);

        // ❌ REMOVE object version
        // Task<List<object>> GetOrdersAsync(Guid userId);

        // ✔ REPLACE WITH DTO VERSION
        Task<List<AdminOrderDto>> GetAllOrdersAsync();

        Task<OrderResponse?> GetOrderByIdAsync(Guid orderId);

        Task UpdateOrderStatusAsync(
            Guid orderId,
            string status);

        Task CancelOrderAsync(Guid orderId);
    }
}