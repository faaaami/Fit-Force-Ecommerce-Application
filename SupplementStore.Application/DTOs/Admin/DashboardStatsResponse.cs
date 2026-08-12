namespace SupplementStore.Application.DTOs.Admin;

public class DashboardStatsResponse
{
    public int TotalUsers { get; set; }

    public int TotalProducts { get; set; }

    public int TotalOrders { get; set; }

    public decimal TotalRevenue { get; set; }
    public List<OrderRevenueDto> Orders { get; set; } = new();
}