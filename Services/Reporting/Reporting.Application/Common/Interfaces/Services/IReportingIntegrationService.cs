using Reporting.Application.Features.Common.Dtos;
using Shared.Common;

namespace Reporting.Application.Common.Interfaces.Services;

public interface IReportingIntegrationService
{
    // ── Franchisee dashboard ─────────────────────────────────────────────────
    /// <summary>Doanh thu tháng hiện tại của franchisee (tất cả stores)</summary>
    Task<FranchiseeMonthSummaryDto> GetFranchiseeCurrentMonthSummaryAsync(Guid franchiseeId);

    /// <summary>Doanh thu theo từng tháng (6 tháng gần nhất)</summary>
    Task<List<MonthlyRevenueDto>> GetFranchiseeMonthlyRevenueAsync(Guid franchiseeId, int monthsBack = 6);

    /// <summary>Doanh thu breakdown theo từng store</summary>
    Task<List<StoreRevenueDto>> GetFranchiseeRevenueByStoreAsync(Guid franchiseeId);

    /// <summary>Số store đang Operational của franchisee</summary>
    Task<int> GetOperationalStoreCountAsync(Guid franchiseeId);

    /// <summary>Số PO đang Pending của franchisee</summary>
    Task<int> GetPendingPurchaseOrderCountAsync(Guid franchiseeId);

    // ── Manager dashboard ────────────────────────────────────────────────────
    Task<Tuple<decimal, decimal, decimal, int, List<RecentOrderDto>>> GetStoreOrderMetricsAsync(Guid storeId);
    Task<List<LowStockProductDto>>   GetLowStockProductsAsync(Guid storeId);
    Task<List<PendingDeliveryPODto>> GetPendingShippedPOsAsync(Guid storeId);

    // ── Admin dashboard ──────────────────────────────────────────────────────
    Task<List<FranchiseeRoyaltySummaryDto>> GetAdminRoyaltySummaryAsync();
}

/// <summary>Tổng hợp doanh thu tháng hiện tại từ Order Service</summary>
public class FranchiseeMonthSummaryDto
{
    public decimal TotalRevenue { get; set; }
    public decimal TotalRoyalty { get; set; }
    public decimal NetRevenue   { get; set; }
}
