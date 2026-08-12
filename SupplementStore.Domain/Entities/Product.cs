namespace SupplementStore.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public bool IsFeatured { get; set; } = false;


    public decimal Price { get; set; }
    public int Stock { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }

    // FK
    public Guid CategoryId { get; set; }
    public string? ImageUrl { get; set; }

    // Navigation
    public Category? Category { get; set; }
}