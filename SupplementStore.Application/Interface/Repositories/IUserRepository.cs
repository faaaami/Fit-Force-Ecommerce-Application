using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interface.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task<User?> GetByIdAsync(Guid id);

        Task<List<User>> GetAllAsync();
        Task<User?> GetByResetTokenAsync(string token);

        Task<int> GetTotalUsersAsync();

        Task AddAsync(User user);

        Task SaveChangesAsync();
    }
}