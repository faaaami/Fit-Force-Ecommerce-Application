using Microsoft.EntityFrameworkCore;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<WishlistItem> WishlistItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }

  public DbSet<Address>Addresses { get; set; }
    public DbSet< ContactMessage>ContactMessages { get; set; }


    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<KnowledgeArticle> KnowledgeArticles { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<OrderStatusHistory> OrderStatusHistory { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Announcement> Announcements { get; set; }



    protected override void OnModelCreating(
     ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Reviews: one per customer per product
        modelBuilder.Entity<Review>(r =>
        {
            r.HasIndex(x => new { x.ProductId, x.UserId }).IsUnique();
            r.Property(x => x.Title).HasMaxLength(100);
            r.Property(x => x.Comment).HasMaxLength(2000);
            r.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
            r.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Product>()
            .Property(p => p.AverageRating)
            .HasPrecision(3, 2);

        modelBuilder.Entity<OrderStatusHistory>(h =>
        {
            h.Property(x => x.FromStatus).HasMaxLength(20);
            h.Property(x => x.ToStatus).HasMaxLength(20);
            h.Property(x => x.Note).HasMaxLength(300);
            h.Property(x => x.ChangedBy).HasMaxLength(200);
        });

        // Coupons
        modelBuilder.Entity<Coupon>(c =>
        {
            c.HasIndex(x => x.Code).IsUnique();
            c.Property(x => x.Code).HasMaxLength(30);
            c.Property(x => x.Description).HasMaxLength(200);
            c.Property(x => x.DiscountType).HasMaxLength(20);
            c.Property(x => x.Scope).HasMaxLength(20);
            c.Property(x => x.DiscountValue).HasPrecision(18, 2);
            c.Property(x => x.MaxDiscount).HasPrecision(18, 2);
            c.Property(x => x.MinOrderAmount).HasPrecision(18, 2);
            c.HasMany(x => x.Products).WithMany().UsingEntity(j => j.ToTable("CouponProducts"));
            c.HasMany(x => x.Categories).WithMany().UsingEntity(j => j.ToTable("CouponCategories"));
        });

        modelBuilder.Entity<Order>(o =>
        {
            o.Property(x => x.Subtotal).HasPrecision(18, 2);
            o.Property(x => x.DiscountAmount).HasPrecision(18, 2);
            o.Property(x => x.CouponCode).HasMaxLength(30);
            o.HasOne(x => x.Coupon).WithMany().HasForeignKey(x => x.CouponId).OnDelete(DeleteBehavior.SetNull);
            o.Property(x => x.PaymentMethod).HasMaxLength(20).HasDefaultValue("COD");
            o.Property(x => x.CourierName).HasMaxLength(100);
            o.Property(x => x.TrackingNumber).HasMaxLength(100);
            o.HasMany(x => x.History).WithOne(h => h.Order).HasForeignKey(h => h.OrderId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>()
            .HasMany(u => u.RefreshTokens)
            .WithOne(r => r.User)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Notification>(e =>
        {
            e.Property(x => x.Audience).HasMaxLength(20);
            e.Property(x => x.Type).HasMaxLength(50);
            e.Property(x => x.Title).HasMaxLength(200);
            e.Property(x => x.Message).HasMaxLength(2000);
            e.Property(x => x.Link).HasMaxLength(300);
            e.HasIndex(x => new { x.UserId, x.Audience, x.IsRead });
        });

        modelBuilder.Entity<Announcement>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200);
            e.Property(x => x.Message).HasMaxLength(2000);
            e.Property(x => x.Link).HasMaxLength(300);
            e.Property(x => x.SentBy).HasMaxLength(200);
        });

        // Admin queues filter by status and list newest first.
        modelBuilder.Entity<Order>()
            .HasIndex(o => new { o.Status, o.CreatedAt });

        // Order -> Address
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Address)
            .WithMany()
            .HasForeignKey(o => o.AddressId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order -> OrderItems
        modelBuilder.Entity<Order>()
            .HasMany(o => o.OrderItems)
            .WithOne(oi => oi.Order)
            .HasForeignKey(oi => oi.OrderId);

        // OrderItem -> Product
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
    .HasQueryFilter(p => !p.IsDeleted);
    }



}