using SupplementStore.Application.DTOs.Realtime;
using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.DTOs.Reviews;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IProductRepository _productRepository;
    private readonly INotificationPublisher _notifier;

    public ReviewService(
        IReviewRepository reviewRepository,
        IProductRepository productRepository,
        INotificationPublisher notifier)
    {
        _reviewRepository = reviewRepository;
        _productRepository = productRepository;
        _notifier = notifier;
    }

    private static DateTime AsUtc(DateTime value) =>
        DateTime.SpecifyKind(value, DateTimeKind.Utc);

    private static string AuthorName(User? user)
    {
        if (user == null) return "FitForce customer";

        var first = user.FirstName?.Trim() ?? "";
        var last = user.LastName?.Trim() ?? "";

        if (first.Length == 0) return "FitForce customer";

        return last.Length > 0 ? $"{first} {char.ToUpperInvariant(last[0])}." : first;
    }

    private static ReviewResponse Map(Review r, Guid? userId) => new()
    {
        Id = r.Id,
        Rating = r.Rating,
        Title = r.Title,
        Comment = r.Comment,
        AuthorName = AuthorName(r.User),
        CreatedAt = AsUtc(r.CreatedAt),
        UpdatedAt = r.UpdatedAt.HasValue ? AsUtc(r.UpdatedAt.Value) : null,
        IsMine = userId.HasValue && r.UserId == userId.Value
    };

    public async Task<ProductReviewsResponse> GetForProductAsync(Guid productId, Guid? userId, string? sort)
    {
        var product = await _productRepository.GetByIdAsync(productId);

        if (product == null || product.IsDeleted)
            throw new NotFoundException("Product not found");

        var reviews = await _reviewRepository.GetByProductIdAsync(productId);

        IEnumerable<Review> ordered = sort switch
        {
            "highest" => reviews.OrderByDescending(r => r.Rating).ThenByDescending(r => r.CreatedAt),
            "lowest" => reviews.OrderBy(r => r.Rating).ThenByDescending(r => r.CreatedAt),
            _ => reviews.OrderByDescending(r => r.CreatedAt)
        };

        var response = new ProductReviewsResponse
        {
            AverageRating = product.AverageRating,
            ReviewCount = product.ReviewCount,
            Reviews = ordered.Select(r => Map(r, userId)).ToList()
        };

        foreach (var r in reviews)
            response.Breakdown[r.Rating - 1]++;

        if (userId.HasValue)
        {
            var mine = reviews.FirstOrDefault(r => r.UserId == userId.Value);
            response.MyReview = mine == null ? null : Map(mine, userId);
            response.CanReview = mine != null
                || await _reviewRepository.HasPurchasedAsync(userId.Value, productId);
        }

        return response;
    }

    // Creates the customer's review, or updates it if they already wrote one.
    public async Task<ReviewResponse> UpsertAsync(Guid userId, Guid productId, CreateReviewRequest request)
    {
        if (request.Rating < 1 || request.Rating > 5)
            throw new BadRequestException("Rating must be between 1 and 5 stars");

        var product = await _productRepository.GetByIdAsync(productId);

        if (product == null || product.IsDeleted)
            throw new NotFoundException("Product not found");

        var review = await _reviewRepository.GetByUserAndProductAsync(userId, productId);
        var isNew = review == null;

        if (review == null)
        {
            if (!await _reviewRepository.HasPurchasedAsync(userId, productId))
                throw new BadRequestException("You can review products you have ordered");

            review = new Review
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                UserId = userId
            };

            await _reviewRepository.AddAsync(review);
        }
        else
        {
            review.UpdatedAt = DateTime.UtcNow;
        }

        review.Rating = request.Rating;
        review.Title = (request.Title ?? "").Trim();
        review.Comment = (request.Comment ?? "").Trim();

        await _reviewRepository.SaveChangesAsync();
        await RefreshProductRatingAsync(productId);

        if (isNew)
            await _notifier.ToAdminsAsync(new RealtimeEvent("review.created", "New review",
                $"{request.Rating}★ on {product.Name}", new { productId, rating = request.Rating }));

        var saved = await _reviewRepository.GetByUserAndProductAsync(userId, productId);

        return Map(saved!, userId);
    }

    public async Task DeleteOwnAsync(Guid userId, Guid reviewId)
    {
        var review = await _reviewRepository.GetByIdAsync(reviewId);

        if (review == null || review.UserId != userId)
            throw new NotFoundException("Review not found");

        await RemoveAsync(review);
    }

    public async Task<List<AdminReviewResponse>> GetAllAsync()
    {
        var reviews = await _reviewRepository.GetAllAsync();

        return reviews.Select(r => new AdminReviewResponse
        {
            Id = r.Id,
            ProductId = r.ProductId,
            ProductName = r.Product?.Name ?? "Deleted product",
            ProductImageUrl = r.Product?.ImageUrl,
            CustomerName = r.User == null ? "Unknown" : $"{r.User.FirstName} {r.User.LastName}".Trim(),
            CustomerEmail = r.User?.Email ?? "",
            Rating = r.Rating,
            Title = r.Title,
            Comment = r.Comment,
            CreatedAt = AsUtc(r.CreatedAt)
        }).ToList();
    }

    public async Task DeleteAsync(Guid reviewId)
    {
        var review = await _reviewRepository.GetByIdAsync(reviewId)
            ?? throw new NotFoundException("Review not found");

        await RemoveAsync(review);
    }

    private async Task RemoveAsync(Review review)
    {
        _reviewRepository.Remove(review);
        await _reviewRepository.SaveChangesAsync();
        await RefreshProductRatingAsync(review.ProductId);
    }

    private async Task RefreshProductRatingAsync(Guid productId)
    {
        var product = await _productRepository.GetByIdAsync(productId);

        if (product == null) return;

        var reviews = await _reviewRepository.GetByProductIdAsync(productId);

        product.ReviewCount = reviews.Count;
        product.AverageRating = reviews.Count == 0
            ? 0
            : Math.Round((decimal)reviews.Average(r => r.Rating), 1);

        await _productRepository.SaveChangesAsync();
    }
}
