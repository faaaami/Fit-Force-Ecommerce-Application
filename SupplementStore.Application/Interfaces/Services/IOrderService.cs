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
            string? couponCode = null,
            string? paymentMethod = null);

        Task<List<AdminOrderDto>> GetAllOrdersAsync();
        Task<AdminOrderDto?> GetAdminOrderAsync(Guid orderId);

        // userId limits the lookup to that customer's orders; admins pass null.
        Task<OrderResponse?> GetOrderByIdAsync(Guid orderId, Guid? userId = null);

        // Admin: move an order one step forward (or cancel it). Throws on any other move.
        Task<AdminOrderDto> UpdateOrderStatusAsync(
            Guid orderId,
            UpdateOrderStatusRequest request,
            string changedBy);

        // Customer: only their own Pending orders.
        Task CancelOrderAsync(Guid orderId, Guid userId);

        // Admin: any order that hasn't shipped yet.
        Task<AdminOrderDto> AdminCancelOrderAsync(Guid orderId, string? reason, string changedBy);
    }
}
