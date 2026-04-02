using Reporting.Application.Common.Interfaces.Services;
using Reporting.Application.Features.Common.Dtos;
using Shared.Common;

namespace Reporting.Infrastructure.Services;

public class AdminDashboardService : IAdminDashboardService
{
    private readonly IReportingIntegrationService _integrationService;

    public AdminDashboardService(IReportingIntegrationService integrationService)
        => _integrationService = integrationService;

    public async Task<ApiResponse<AdminDashboardDto>> GetDashboardAsync(int monthsBack)
    {
        var breakdowns = await _integrationService.GetAdminRoyaltySummaryAsync();

        var totalThisMonth = breakdowns.Sum(b => b.RoyaltyThisMonth);
        var totalThisYear  = breakdowns.Sum(b => b.RoyaltyThisYear);
        var totalAllTime   = breakdowns.Sum(b => b.RoyaltyTotal);

        var dto = new AdminDashboardDto
        {
            MonthsBack            = monthsBack,
            TotalRoyaltyThisMonth = totalThisMonth,
            TotalRoyaltyThisYear  = totalThisYear,
            TotalRoyaltyAllTime   = totalAllTime,
            ActiveFranchiseeCount = breakdowns.Count,
            FranchiseeBreakdowns  = breakdowns
        };

        return ApiResponse<AdminDashboardDto>.Success(dto);
    }
}
