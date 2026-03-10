using Order.Application.DTOs;

namespace Order.Application.Interface.Services
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto request, Guid storeId, Guid franchiseeId, Guid staffId);
        Task<OrderMetricsDto> GetStoreMetricsAsync(Guid storeId);
        Task<FranchiseeRevenueDto> GetFranchiseeRevenueAsync(Guid franchiseeId, string period);
        Task<FranchiseeRevenueBreakdownDto> GetFranchiseeMonthlyRevenueAsync(Guid franchiseeId, int monthsBack = 6);
    }
}
