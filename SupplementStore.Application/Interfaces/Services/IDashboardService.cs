using SupplementStore.Application.DTOs.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<DashboardStatsResponse> GetStatsAsync();


    }
}
