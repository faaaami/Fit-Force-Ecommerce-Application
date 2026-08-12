using Microsoft.EntityFrameworkCore;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Domain.Entities;
using SupplementStore.Infrastructure.Persistence;

namespace SupplementStore.Infrastructure.Repositories;

public class WishlistRepository : IWishlistRepository
{
    private readonly AppDbContext _context;

    public WishlistRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(WishlistItem item)
    {
        await _context.WishlistItems.AddAsync(item);
    }

    public async Task<List<WishlistItem>> GetByUserIdAsync(Guid userId)
    {
        return await _context.WishlistItems
            .Include(x => x.Product)
            .Where(x => x.UserId == userId)
            .ToListAsync();
    }

    public async Task<WishlistItem?> GetByIdAsync(Guid id)
    {
        return await _context.WishlistItems
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task DeleteAsync(WishlistItem item)
    {
        _context.WishlistItems.Remove(item);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}