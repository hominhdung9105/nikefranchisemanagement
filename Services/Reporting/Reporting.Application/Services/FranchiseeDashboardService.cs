using Reporting.Application.DTOs;
using Reporting.Application.Interface.Services;

namespace Reporting.Application.Services
{
    public class FranchiseeDashboardService : IFranchiseeDashboardService
    {
        private readonly IReportingIntegrationService _integrationService;

        public FranchiseeDashboardService(IReportingIntegrationService integrationService)
        {
            _integrationService = integrationService;
        }

        public async Task<FranchiseeDashboardDto> GetDashboardAsync(Guid franchiseeId)
        {
            // Gọi song song tới các service khác
            var orderMetricsTask = _integrationService.GetFranchiseeOrderMetricsAsync(franchiseeId);
            var royaltyTask = _integrationService.GetTotalRoyaltyByFranchiseeAsync(franchiseeId);
            var lowStockTask = _integrationService.GetAllLowStockByFranchiseeAsync(franchiseeId);

            await Task.WhenAll(orderMetricsTask, royaltyTask, lowStockTask);

            var metrics = orderMetricsTask.Result;
            var totalRoyalty = royaltyTask.Result;
            var lowStock = lowStockTask.Result;

            return new FranchiseeDashboardDto
            {
                RevenueToday = metrics.RevenueToday,
                RevenueThisWeek = metrics.RevenueThisWeek,
                RevenueThisMonth = metrics.RevenueThisMonth,
                TotalOrdersToday = metrics.TotalOrdersToday,
                RecentOrders = metrics.RecentOrders,
                TotalRoyaltyPaid = totalRoyalty,
                RoyaltyPaidThisMonth = 0m, // TODO: tách royalty theo tháng khi Franchise service expose endpoint
                LowStockProducts = lowStock
            };
        }
    }
}
