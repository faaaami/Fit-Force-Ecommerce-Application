using Microsoft.EntityFrameworkCore;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Domain.Entities;
using SupplementStore.Infrastructure.Persistence;

namespace SupplementStore.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Review>> GetByProductIdAsync(Guid productId) =>
        _context.Reviews
            .Include(r => r.User)
            .Where(r => r.ProductId == productId)
            .ToListAsync();

    public Task<List<Review>> GetAllAsync() =>
        _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Product)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public Task<Review?> GetByIdAsync(Guid id) =>
        _context.Reviews.FirstOrDefaultAsync(r => r.Id == id);

    public Task<Review?> GetByUserAndProductAsync(Guid userId, Guid productId) =>
        _context.Reviews
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId);

    public Task<bool> HasPurchasedAsync(Guid userId, Guid productId) =>
        _context.OrderItems.AnyAsync(i =>
            i.ProductId == productId &&
            i.Order != null &&
            i.Order.UserId == userId &&
            i.Order.Status != "Cancelled");

    public async Task AddAsync(Review review) =>
        await _context.Reviews.AddAsync(review);

    public void Remove(Review review) =>
        _context.Reviews.Remove(review);

    public Task SaveChangesAsync() =>
        _context.SaveChangesAsync();
}
