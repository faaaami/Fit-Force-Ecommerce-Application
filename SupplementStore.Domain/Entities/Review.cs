namespace SupplementStore.Domain.Entities;

// One review per customer per product (unique index on ProductId + UserId).
public class Review
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }
    public Product? Product { get; set; }

    public Guid UserId { get; set; }
    public User? User { get; set; }

    // 1 to 5 stars
    public int Rating { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
