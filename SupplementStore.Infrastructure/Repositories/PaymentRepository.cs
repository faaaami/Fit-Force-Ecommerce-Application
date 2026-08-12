using Microsoft.EntityFrameworkCore;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Domain.Entities;
using SupplementStore.Infrastructure.Persistence;

namespace SupplementStore.Infrastructure.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _context;

    public PaymentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
    }

    public async Task<Payment?> GetByOrderIdAsync(Guid orderId)
    {
        return await _context.Payments
            .FirstOrDefaultAsync(x => x.OrderId == orderId);
    }


    public async Task<Payment?> GetByRazorpayOrderIdAsync(
    string razorpayOrderId)
    {
        return await _context.Payments
            .FirstOrDefaultAsync(x =>
                x.RazorpayOrderId == razorpayOrderId);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}