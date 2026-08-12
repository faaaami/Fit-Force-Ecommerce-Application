using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task AddAsync(Category category);

        Task<Category?> GetByIdAsync(Guid id);

        Task<List<Category>> GetAllAsync();

        Task DeleteAsync(Category category);

        Task<int> GetTotalCategoriesAsync();

        void Update(Category category);

        Task SaveChangesAsync();
    }
}