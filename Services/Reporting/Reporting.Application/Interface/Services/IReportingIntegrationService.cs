using Reporting.Application.DTOs;

namespace Reporting.Application.Interface.Services
{
    public interface IReportingIntegrationService
    {
        Task<Tuple<decimal, decimal, decimal, int, List<RecentOrderDto>>> GetStoreOrderMetricsAsync(Guid storeId);
        Task<List<LowStockProductDto>> GetLowStockProductsAsync(Guid storeId);
        Task<List<PendingDeliveryPODto>> GetPendingShippedPOsAsync(Guid storeId);
    }
}
