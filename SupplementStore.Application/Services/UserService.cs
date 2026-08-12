using SupplementStore.Application.DTOs.Admin;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;

        public UserService(
            IUserRepository userRepository,
            IProductRepository productRepository,
            IOrderRepository orderRepository)
        {
            _userRepository = userRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task BlockUserAsync(Guid userId)
        {
            var user =
                await _userRepository.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("User not found");

            user.IsBlocked = true;

            await _userRepository.SaveChangesAsync();
        }

        public async Task UnblockUserAsync(Guid userId)
        {
            var user =
                await _userRepository.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("User not found");

            user.IsBlocked = false;

            await _userRepository.SaveChangesAsync();
        }

        public async Task ChangeRoleAsync(
            Guid userId,
            string role)
        {
            var user =
                await _userRepository.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("User not found");

            user.Role = role;

            await _userRepository.SaveChangesAsync();
        }

        public async Task<DashboardStatsResponse> GetDashboardAsync()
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
}