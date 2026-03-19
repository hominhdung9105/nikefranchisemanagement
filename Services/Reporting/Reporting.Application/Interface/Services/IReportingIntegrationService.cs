using Reporting.Application.DTOs;

namespace Reporting.Application.Interface.Services
{
    public interface IReportingIntegrationService
    {
        // Manager dashboard
        Task<Tuple<decimal, decimal, decimal, int, List<RecentOrderDto>>> GetStoreOrderMetricsAsync(Guid storeId);
        Task<List<LowStockProductDto>> GetLowStockProductsAsync(Guid storeId);
        Task<List<PendingDeliveryPODto>> GetPendingShippedPOsAsync(Guid storeId);

        // Franchisee dashboard
        Task<(decimal RevenueToday, decimal RevenueThisWeek, decimal RevenueThisMonth, int TotalOrdersToday, List<RecentOrderDto> RecentOrders)> GetFranchiseeOrderMetricsAsync(Guid franchiseeId);
        Task<decimal> GetTotalRoyaltyByFranchiseeAsync(Guid franchiseeId);
        Task<List<LowStockProductDto>> GetAllLowStockByFranchiseeAsync(Guid franchiseeId);

        // Admin dashboard
        Task<List<FranchiseeRoyaltySummaryDto>> GetAdminRoyaltySummaryAsync();
    }
}
