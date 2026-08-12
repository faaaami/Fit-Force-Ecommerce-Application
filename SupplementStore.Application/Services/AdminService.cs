using SupplementStore.Application.DTOs.Admin;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.Application.Services;

public class AdminService : IAdminService
{
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;

    public AdminService(
        IUserRepository userRepository,
        IProductRepository productRepository,
        IOrderRepository orderRepository)
    {
        _userRepository = userRepository;
        _productRepository = productRepository;
        _orderRepository = orderRepository;
    }

    public async Task<DashboardStatsResponse>
        GetDashboardStatsAsync()
    {
        return new DashboardStatsResponse
        {
            TotalUsers =
                await _userRepository.GetTotalUsersAsync(),

            TotalProducts =
                await _productRepository.GetTotalProductsAsync(),

            TotalOrders =
                await _orderRepository.GetTotalOrdersAsync(),

            TotalRevenue =
                await _orderRepository.GetTotalRevenueAsync()
        };
    }
}