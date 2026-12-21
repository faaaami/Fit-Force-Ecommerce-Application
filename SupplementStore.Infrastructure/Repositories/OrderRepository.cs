using Microsoft.EntityFrameworkCore;
using SupplementStore.Application.DTOs.Admin;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Domain.Entities;
using SupplementStore.Infrastructure.Persistence;

namespace SupplementStore.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddOrderAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
    }

    public async Task AddOrderItemsAsync(List<OrderItem> items)
    {
        await _context.OrderItems.AddRangeAsync(items);
    }

    public async Task<List<Order>> GetOrdersByUserIdAsync(Guid userId)
    {
        return await _context.Orders
            .Include(x => x.OrderItems)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(Guid orderId)
    {
        return await _context.Orders
            .Include(x => x.User)
            .Include(x => x.Address)
            .Include(x => x.History)
            .Include(x => x.OrderItems)
            .ThenInclude(x => x.Product)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == orderId);
    }
    public async Task<List<Order>> GetAllOrdersAsync()
    {
        return await _context.Orders
            .Include(o => o.User)
            .Include(o => o.Address)
            .Include(o => o.History)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .AsSplitQuery()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }
    // Every order that isn't cancelled counts towards revenue,
    // so the chart matches the dashboard's revenue total.
    public async Task<List<OrderRevenueDto>> GetRevenueChartAsync()
    {
        var rows = await _context.Orders
            .Where(o => o.Status != "Cancelled")
            .OrderBy(o => o.CreatedAt)
            .Select(o => new OrderRevenueDto
            {
                Date = o.CreatedAt,
                Total = o.TotalPrice
            })
            .ToListAsync();

        rows.ForEach(r => r.Date = DateTime.SpecifyKind(r.Date, DateTimeKind.Utc));

        return rows;
    }


    public async Task<int> GetTotalOrdersAsync()
    {
        return await _context.Orders.CountAsync();
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _context.Orders
            .Where(x => x.Status != "Cancelled")
            .SumAsync(x => x.TotalPrice);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}