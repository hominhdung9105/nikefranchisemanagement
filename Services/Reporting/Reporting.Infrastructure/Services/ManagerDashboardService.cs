using Reporting.Application.Common.Interfaces.Services;
using Reporting.Application.Features.Common.Dtos;

namespace Reporting.Infrastructure.Services;

public class ManagerDashboardService : IManagerDashboardService
{
    private readonly IReportingIntegrationService _integrationService;

    public ManagerDashboardService(IReportingIntegrationService integrationService)
        => _integrationService = integrationService;

    public async Task<ManagerDashboardDto> GetDashboardStatsAsync(Guid storeId)
    {
        var orderMetricsTask = _integrationService.GetStoreOrderMetricsAsync(storeId);
        var inventoryTask    = _integrationService.GetLowStockProductsAsync(storeId);
        var poTask           = _integrationService.GetPendingShippedPOsAsync(storeId);

        await Task.WhenAll(orderMetricsTask, inventoryTask, poTask);

        var orders     = orderMetricsTask.Result;
        var lowStock   = inventoryTask.Result;
        var pendingPOs = poTask.Result;

        return new ManagerDashboardDto
        {
            RevenueToday     = orders.Item1,
            RevenueThisWeek  = orders.Item2,
            RevenueThisMonth = orders.Item3,
            TotalOrdersToday = orders.Item4,
            RecentOrders     = orders.Item5,
            LowStockProducts = lowStock,
            PendingPOs       = pendingPOs
        };
    }
}
