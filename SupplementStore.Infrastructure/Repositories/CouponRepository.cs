using Microsoft.EntityFrameworkCore;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Domain.Entities;
using SupplementStore.Infrastructure.Persistence;

namespace SupplementStore.Infrastructure.Repositories;

public class CouponRepository : ICouponRepository
{
    private const string Cancelled = "Cancelled";
    private readonly AppDbContext _context;

    public CouponRepository(AppDbContext context)
    {
        _context = context;
    }

    private IQueryable<Coupon> WithTargets() =>
        _context.Coupons
            .Include(c => c.Products)
            .Include(c => c.Categories);

    public Task<List<Coupon>> GetAllAsync() =>
        WithTargets().OrderByDescending(c => c.CreatedAt).ToListAsync();

    public Task<Coupon?> GetByIdAsync(Guid id) =>
        WithTargets().FirstOrDefaultAsync(c => c.Id == id);

    public Task<Coupon?> GetByCodeAsync(string code) =>
        WithTargets().FirstOrDefaultAsync(c => c.Code == code);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId = null) =>
        _context.Coupons.AnyAsync(c => c.Code == code && (excludeId == null || c.Id != excludeId));

    public async Task<Dictionary<Guid, (int Uses, decimal Discount)>> GetUsageAsync()
    {
        var rows = await _context.Orders
            .Where(o => o.CouponId != null && o.Status != Cancelled)
            .GroupBy(o => o.CouponId!.Value)
            .Select(g => new { Id = g.Key, Uses = g.Count(), Discount = g.Sum(o => o.DiscountAmount) })
            .ToListAsync();

        return rows.ToDictionary(r => r.Id, r => (r.Uses, r.Discount));
    }

    public Task<int> CountUsesAsync(Guid couponId) =>
        _context.Orders.CountAsync(o => o.CouponId == couponId && o.Status != Cancelled);

    public Task<int> CountUserUsesAsync(Guid couponId, Guid userId) =>
        _context.Orders.CountAsync(o => o.CouponId == couponId && o.UserId == userId && o.Status != Cancelled);

    public Task<bool> UserHasOrdersAsync(Guid userId) =>
        _context.Orders.AnyAsync(o => o.UserId == userId && o.Status != Cancelled);

    public Task<List<Product>> GetProductsAsync(IEnumerable<Guid> ids)
    {
        var list = ids.Distinct().ToList();
        return _context.Products.Where(p => list.Contains(p.Id) && !p.IsDeleted).ToListAsync();
    }

    public Task<List<Category>> GetCategoriesAsync(IEnumerable<Guid> ids)
    {
        var list = ids.Distinct().ToList();
        return _context.Categories.Where(c => list.Contains(c.Id)).ToListAsync();
    }

    public async Task AddAsync(Coupon coupon) =>
        await _context.Coupons.AddAsync(coupon);

    public void Remove(Coupon coupon) =>
        _context.Coupons.Remove(coupon);

    public Task SaveChangesAsync() =>
        _context.SaveChangesAsync();
}
