using Reporting.Application.Common.Interfaces.Services;
using Reporting.Application.Features.Common.Dtos;
using Shared.Common;

namespace Reporting.Infrastructure.Services;

public class FranchiseeDashboardService : IFranchiseeDashboardService
{
    private readonly IReportingIntegrationService _integrationService;

    public FranchiseeDashboardService(IReportingIntegrationService integrationService)
        => _integrationService = integrationService;

    public async Task<ApiResponse<FranchiseeDashboardDto>> GetDashboardAsync(Guid franchiseeId)
    {
        var orderMetricsTask = _integrationService.GetFranchiseeOrderMetricsAsync(franchiseeId);
        var royaltyTask      = _integrationService.GetTotalRoyaltyByFranchiseeAsync(franchiseeId);
        var lowStockTask     = _integrationService.GetAllLowStockByFranchiseeAsync(franchiseeId);

        await Task.WhenAll(orderMetricsTask, royaltyTask, lowStockTask);

        var metrics      = orderMetricsTask.Result;
        var totalRoyalty = royaltyTask.Result;
        var lowStock     = lowStockTask.Result;

        var dto = new FranchiseeDashboardDto
        {
            RevenueToday         = metrics.RevenueToday,
            RevenueThisWeek      = metrics.RevenueThisWeek,
            RevenueThisMonth     = metrics.RevenueThisMonth,
            TotalOrdersToday     = metrics.TotalOrdersToday,
            RecentOrders         = metrics.RecentOrders,
            TotalRoyaltyPaid     = totalRoyalty,
            RoyaltyPaidThisMonth = 0m,
            LowStockProducts     = lowStock
        };

        return ApiResponse<FranchiseeDashboardDto>.Success(dto);
    }
}
