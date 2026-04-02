using Reporting.Application.Common.Interfaces.Services;
using Reporting.Application.Features.Common.Dtos;
using Shared.Common;

namespace Reporting.Infrastructure.Services;

public class FranchiseeDashboardService : IFranchiseeDashboardService
{
    private readonly IReportingIntegrationService _integrationService;

    public FranchiseeDashboardService(IReportingIntegrationService integrationService)
        => _integrationService = integrationService;

    public async Task<ApiResponse<FranchiseeDashboardDto>> GetDashboardAsync(Guid franchiseeId, int monthsBack)
    {
        // Gọi song song tất cả nguồn dữ liệu
        var monthSummaryTask    = _integrationService.GetFranchiseeCurrentMonthSummaryAsync(franchiseeId);
        var monthlyRevenueTask  = _integrationService.GetFranchiseeMonthlyRevenueAsync(franchiseeId, monthsBack);
        var storeRevenueTask    = _integrationService.GetFranchiseeRevenueByStoreAsync(franchiseeId);
        var storeCountTask      = _integrationService.GetOperationalStoreCountAsync(franchiseeId);
        var pendingPOCountTask  = _integrationService.GetPendingPurchaseOrderCountAsync(franchiseeId);

        await Task.WhenAll(
            monthSummaryTask,
            monthlyRevenueTask,
            storeRevenueTask,
            storeCountTask,
            pendingPOCountTask);

        var summary     = monthSummaryTask.Result;
        var monthly     = monthlyRevenueTask.Result;
        var byStore     = storeRevenueTask.Result;
        var storeCount  = storeCountTask.Result;
        var pendingCount = pendingPOCountTask.Result;

        var dto = new FranchiseeDashboardDto
        {
            MonthsBack                 = monthsBack,
            TotalRevenueThisMonth      = summary.TotalRevenue,
            TotalRoyaltyFeeThisMonth   = summary.TotalRoyalty,
            NetProfitThisMonth         = summary.TotalRevenue - summary.TotalRoyalty,
            ActiveStoreCount           = storeCount,
            PendingPurchaseOrderCount  = pendingCount,
            MonthlyRevenue             = monthly,
            StoreRevenues              = byStore
        };

        return ApiResponse<FranchiseeDashboardDto>.Success(dto);
    }
}
