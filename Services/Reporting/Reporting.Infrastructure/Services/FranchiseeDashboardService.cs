using Microsoft.EntityFrameworkCore;
using Reporting.Application.Common.Interfaces.Services;
using Reporting.Application.Features.Common.Dtos;
using Reporting.Domain.Entities;
using Reporting.Infrastructure.Persistence;
using Shared.Common;

namespace Reporting.Infrastructure.Services;

public class FranchiseeDashboardService : IFranchiseeDashboardService
{
    private readonly IReportingIntegrationService _integrationService;
    private readonly ReportingDbContext _context;

    public FranchiseeDashboardService(
        IReportingIntegrationService integrationService,
        ReportingDbContext context)
    {
        _integrationService = integrationService;
        _context = context;
    }

    public async Task<ApiResponse<FranchiseeDashboardDto>> GetDashboardAsync(Guid franchiseeId, int monthsBack)
    {
        var currentPeriod = DateTime.UtcNow.ToString("yyyy-MM");
        var minPeriod = DateTime.UtcNow.AddMonths(-(monthsBack - 1)).ToString("yyyy-MM");

        var monthlyReportsTask = _context.MonthlyRoyaltyReports
            .AsNoTracking()
            .Where(x => x.FranchiseeId == franchiseeId && string.Compare(x.Period, minPeriod) >= 0)
            .OrderBy(x => x.Period)
            .ToListAsync();
        var storeRevenueTask = _integrationService.GetFranchiseeRevenueByStoreAsync(franchiseeId);
        var storeCountTask = _integrationService.GetOperationalStoreCountAsync(franchiseeId);
        var pendingPOCountTask = _integrationService.GetPendingPurchaseOrderCountAsync(franchiseeId);

        await Task.WhenAll(monthlyReportsTask, storeRevenueTask, storeCountTask, pendingPOCountTask);

        var reports = await monthlyReportsTask;
        var activeStoreCount = await storeCountTask;
        var pendingPurchaseOrderCount = await pendingPOCountTask;
        var storeRevenues = await storeRevenueTask;
        var currentReport = reports.FirstOrDefault(x => x.Period == currentPeriod);

        var dto = new FranchiseeDashboardDto
        {
            MonthsBack = monthsBack,
            TotalRevenueThisMonth = currentReport?.GrossRevenue ?? 0m,
            TotalRoyaltyFeeThisMonth = currentReport?.TotalRoyaltyFee ?? 0m,
            NetProfitThisMonth = currentReport?.NetRevenue ?? 0m,
            ActiveStoreCount = activeStoreCount,
            PendingPurchaseOrderCount = pendingPurchaseOrderCount,
            MonthlyRevenue = BuildMonthlyRevenueSeries(reports, monthsBack),
            StoreRevenues = storeRevenues
        };

        return ApiResponse<FranchiseeDashboardDto>.Success(dto);
    }

    private static List<MonthlyRevenueDto> BuildMonthlyRevenueSeries(
        IReadOnlyCollection<MonthlyRoyaltyReport> reports,
        int monthsBack)
    {
        var reportMap = reports.ToDictionary(x => x.Period, x => x);
        var series = new List<MonthlyRevenueDto>(monthsBack);

        for (var index = monthsBack - 1; index >= 0; index--)
        {
            var month = DateTime.UtcNow.AddMonths(-index);
            var period = month.ToString("yyyy-MM");
            var report = reportMap.GetValueOrDefault(period);

            series.Add(new MonthlyRevenueDto
            {
                Label = $"Month {month.Month}",
                Year = month.Year,
                Month = month.Month,
                TotalRevenue = report?.GrossRevenue ?? 0m,
                TotalRoyalty = report?.TotalRoyaltyFee ?? 0m,
                NetRevenue = report?.NetRevenue ?? 0m
            });
        }

        return series;
    }
}
