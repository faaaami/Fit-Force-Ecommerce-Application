using SupplementStore.Application.DTOs.Reviews;

namespace SupplementStore.Application.Interfaces.Services;

public interface IReviewService
{
    Task<ProductReviewsResponse> GetForProductAsync(Guid productId, Guid? userId, string? sort);
    Task<ReviewResponse> UpsertAsync(Guid userId, Guid productId, CreateReviewRequest request);
    Task DeleteOwnAsync(Guid userId, Guid reviewId);

    Task<List<AdminReviewResponse>> GetAllAsync();
    Task DeleteAsync(Guid reviewId);
}
