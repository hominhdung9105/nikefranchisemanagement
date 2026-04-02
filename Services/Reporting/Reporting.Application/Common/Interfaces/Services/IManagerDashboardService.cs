using Reporting.Application.Features.Common.Dtos;
using Shared.Common;

namespace Reporting.Application.Common.Interfaces.Services;

public interface IManagerDashboardService
{
    Task<ApiResponse<ManagerDashboardDto>> GetDashboardStatsAsync(Guid storeId, int monthsBack);
}
