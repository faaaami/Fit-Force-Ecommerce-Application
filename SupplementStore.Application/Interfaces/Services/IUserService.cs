using SupplementStore.Application.DTOs.Admin;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<List<User>> GetAllUsersAsync();

        Task<User?> GetUserByIdAsync(Guid id);

        Task ChangeRoleAsync(Guid userId, string role);

        Task BlockUserAsync(Guid userId);

        Task UnblockUserAsync(Guid userId);

        Task<DashboardStatsResponse> GetDashboardAsync();
    }
}