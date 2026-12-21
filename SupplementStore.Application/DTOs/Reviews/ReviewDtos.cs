using System.ComponentModel.DataAnnotations;

namespace SupplementStore.Application.DTOs.Reviews;

public class CreateReviewRequest
{
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars")]
    public int Rating { get; set; }

    [MaxLength(100, ErrorMessage = "Title can be at most 100 characters")]
    public string? Title { get; set; }

    [MaxLength(2000, ErrorMessage = "Review can be at most 2000 characters")]
    public string? Comment { get; set; }
}

public class ReviewResponse
{
    public Guid Id { get; set; }
    public int Rating { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;

    // First name and last initial only, e.g. "Asha K."
    public string AuthorName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsMine { get; set; }
}

public class ProductReviewsResponse
{
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }

    // Number of reviews for each star value, index 0 = 1 star ... index 4 = 5 stars
    public int[] Breakdown { get; set; } = new int[5];

    public List<ReviewResponse> Reviews { get; set; } = new();

    // Only filled for a signed-in customer
    public bool CanReview { get; set; }
    public ReviewResponse? MyReview { get; set; }
}

public class AdminReviewResponse
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
