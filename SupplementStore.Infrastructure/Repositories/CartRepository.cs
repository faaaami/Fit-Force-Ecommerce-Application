using Microsoft.EntityFrameworkCore;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Domain.Entities;
using SupplementStore.Infrastructure.Persistence;

namespace SupplementStore.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(CartItem item)
    {
        await _context.CartItems.AddAsync(item);
    }

    public async Task<List<CartItem>> GetByUserIdAsync(Guid userId)
    {
        return await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToListAsync();
    }

    public async Task<CartItem?> GetByIdAsync(Guid id)
    {
        return await _context.CartItems.FindAsync(id);
    }

    public Task DeleteAsync(CartItem item)
    {
        _context.CartItems.Remove(item);
        return Task.CompletedTask;
    }

    public Task DeleteRangeAsync(List<CartItem> items)
    {
        _context.CartItems.RemoveRange(items);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}