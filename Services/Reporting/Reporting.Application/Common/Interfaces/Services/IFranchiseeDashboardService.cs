using Reporting.Application.Features.Common.Dtos;

namespace Reporting.Application.Common.Interfaces.Services;

public interface IFranchiseeDashboardService
{
    Task<FranchiseeDashboardDto> GetDashboardAsync(Guid franchiseeId);
}
