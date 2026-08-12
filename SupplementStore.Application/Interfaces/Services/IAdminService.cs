using SupplementStore.Application.DTOs.Admin;

namespace SupplementStore.Application.Interfaces.Services;

public interface IAdminService
{
    Task<DashboardStatsResponse> GetDashboardStatsAsync();
}