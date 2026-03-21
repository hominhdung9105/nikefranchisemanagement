using Reporting.Application.Features.Common.Dtos;

namespace Reporting.Application.Common.Interfaces.Services;

public interface IManagerDashboardService
{
    Task<ManagerDashboardDto> GetDashboardStatsAsync(Guid storeId);
}
