using SupplementStore.Application.DTOs.Admin;

namespace SupplementStore.Application.Interface.Service;

public interface IAdminService
{
    Task<DashboardStatsResponse> GetDashboardStatsAsync();
}