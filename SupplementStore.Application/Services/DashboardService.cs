using SupplementStore.Application.DTOs.Admin;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IOrderRepository _orderRepository;

    public DashboardService(
        IUserRepository userRepository,
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IOrderRepository orderRepository)
    {
        _userRepository = userRepository;
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _orderRepository = orderRepository;
    }

    public async Task<DashboardStatsResponse> GetStatsAsync()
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
                await _orderRepository.GetTotalRevenueAsync(),

                Orders = await _orderRepository.GetRevenueChartAsync()
        };
    }
}