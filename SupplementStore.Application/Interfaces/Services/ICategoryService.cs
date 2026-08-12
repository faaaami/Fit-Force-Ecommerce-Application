using SupplementStore.Application.DTOs.Categories;

namespace SupplementStore.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<CategoryResponse> CreateCategoryAsync(
            CreateCategoryRequest request);

        Task<List<CategoryResponse>> GetAllCategoriesAsync();

        Task<CategoryResponse?> GetCategoryByIdAsync(Guid id);

        Task UpdateCategoryAsync(
            Guid id,
            CreateCategoryRequest request);

        Task DeleteCategoryAsync(Guid id);
    }
}