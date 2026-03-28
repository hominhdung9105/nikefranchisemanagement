using Reporting.Application.Common.Interfaces.Services;
using Reporting.Application.Features.Common.Dtos;
using Shared.Common;

namespace Reporting.Infrastructure.Services;

public class ManagerDashboardService : IManagerDashboardService
{
    private readonly IReportingIntegrationService _integrationService;

    public ManagerDashboardService(IReportingIntegrationService integrationService)
        => _integrationService = integrationService;

    public async Task<ApiResponse<ManagerDashboardDto>> GetDashboardStatsAsync(Guid storeId, int monthsBack)
    {
        var orderMetricsTask = _integrationService.GetStoreOrderMetricsAsync(storeId);
        var inventoryTask    = _integrationService.GetLowStockProductsAsync(storeId);
        var poTask           = _integrationService.GetPendingShippedPOsAsync(storeId);

        await Task.WhenAll(orderMetricsTask, inventoryTask, poTask);

        var orders     = orderMetricsTask.Result;
        var lowStock   = inventoryTask.Result;
        var pendingPOs = poTask.Result;

        var dto = new ManagerDashboardDto
        {
            MonthsBack       = monthsBack,
            RevenueToday     = orders.Item1,
            RevenueThisWeek  = orders.Item2,
            RevenueThisMonth = orders.Item3,
            TotalOrdersToday = orders.Item4,
            RecentOrders     = orders.Item5,
            LowStockProducts = lowStock,
            PendingPOs       = pendingPOs
        };

        return ApiResponse<ManagerDashboardDto>.Success(dto);
    }
}
