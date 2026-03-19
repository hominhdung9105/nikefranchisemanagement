using Reporting.Application.DTOs;
using Reporting.Application.Interface.Services;

namespace Reporting.Application.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly IReportingIntegrationService _integrationService;

        public AdminDashboardService(IReportingIntegrationService integrationService)
        {
            _integrationService = integrationService;
        }

        public async Task<AdminDashboardDto> GetDashboardAsync()
        {
            var breakdowns = await _integrationService.GetAdminRoyaltySummaryAsync();

            var totalThisMonth = breakdowns.Sum(b => b.RoyaltyThisMonth);
            var totalAllTime = breakdowns.Sum(b => b.RoyaltyTotal);

            return new AdminDashboardDto
            {
                TotalRoyaltyThisMonth = totalThisMonth,
                TotalRoyaltyThisYear = totalAllTime, // TODO: tách year khi Franchise service expose endpoint riêng
                TotalRoyaltyAllTime = totalAllTime,
                ActiveFranchiseeCount = breakdowns.Count,
                FranchiseeBreakdowns = breakdowns
            };
        }
    }
}
