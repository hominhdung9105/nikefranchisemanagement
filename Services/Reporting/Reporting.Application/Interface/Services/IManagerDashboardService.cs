using Reporting.Application.DTOs;

namespace Reporting.Application.Interface.Services
{
    public interface IManagerDashboardService
    {
        Task<ManagerDashboardDto> GetDashboardStatsAsync(Guid storeId);
    }
}
