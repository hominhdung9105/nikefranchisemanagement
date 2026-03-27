using Reporting.Application.Features.Common.Dtos;
using Shared.Common;

namespace Reporting.Application.Common.Interfaces.Services;

public interface IFranchiseeDashboardService
{
    Task<ApiResponse<FranchiseeDashboardDto>> GetDashboardAsync(Guid franchiseeId, int monthsBack);
}
