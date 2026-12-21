namespace SupplementStore.Application.DTOs.Products;

public class ProductResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }
    public bool IsFeatured { get; set; }
    public Guid CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }
}