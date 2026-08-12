using Microsoft.EntityFrameworkCore;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Domain.Entities;
using SupplementStore.Infrastructure.Persistence;

namespace SupplementStore.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product?> GetByIdIncludingDeletedAsync(Guid id)
    {
        return await _context.Products
            .IgnoreQueryFilters()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<List<Product>> SearchAsync(string keyword)
    {
        keyword = keyword.ToLower();

        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.Name.ToLower().Contains(keyword))
            .ToListAsync();
    }

    public async Task<List<Product>> GetPagedAsync(int page, int pageSize)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<List<Product>> GetDeletedAsync()
    {
        return await _context.Products
            .IgnoreQueryFilters()
            .Include(p => p.Category)
            .Where(p => p.IsDeleted)
            .ToListAsync();
    }

    // 🔥 THIS WAS MISSING (MAIN ERROR FIX)
    public async Task<List<Product>> GetFeaturedProductsAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsFeatured)
            .ToListAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        product.IsDeleted = true;
        product.DeletedAt = DateTime.UtcNow;

        _context.Products.Update(product);

        await Task.CompletedTask;
    }
    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _context.Products
            .Include(x => x.Category)
            .Where(x => !x.IsDeleted)
            .ToListAsync();
    }

    public async Task RestoreAsync(Product product)
    {
        product.IsDeleted = false;
        product.DeletedAt = null;

        _context.Products.Update(product);

        await Task.CompletedTask;
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public async Task<int> GetTotalProductsAsync()
    {
        return await _context.Products.CountAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}