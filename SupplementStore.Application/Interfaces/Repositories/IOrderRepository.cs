using SupplementStore.Application.DTOs.Admin;
using SupplementStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task AddOrderAsync(Order order);

        Task AddOrderItemsAsync(List<OrderItem> items);

        Task<List<Order>> GetOrdersByUserIdAsync(Guid userId);
        Task<List<OrderRevenueDto>> GetRevenueChartAsync();


        Task<Order?> GetOrderByIdAsync(Guid orderId);
        Task<List<Order>> GetAllOrdersAsync();
        Task<int> GetTotalOrdersAsync();

        Task<decimal> GetTotalRevenueAsync();

        Task SaveChangesAsync();
    }
}
