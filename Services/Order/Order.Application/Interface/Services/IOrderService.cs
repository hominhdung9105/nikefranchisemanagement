using Order.Application.DTOs;

namespace Order.Application.Interface.Services;

public interface IOrderService
{
    Task<OrderResponseDto>              CreateOrderAsync(CreateOrderDto request, Guid storeId, Guid franchiseeId, Guid staffId);
    Task<OrderMetricsDto>               GetStoreMetricsAsync(Guid storeId);

    // ── Franchisee dashboard ─────────────────────────────────────────────────
    /// <summary>Tổng revenue + royalty + net tháng hiện tại</summary>
    Task<FranchiseeRevenueDto>          GetFranchiseeRevenueAsync(Guid franchiseeId, string period);

    /// <summary>Revenue theo từng tháng (6 tháng) bao gồm royalty/net</summary>
    Task<List<MonthlyRevenueDto>>       GetFranchiseeMonthlyRevenueAsync(Guid franchiseeId, int monthsBack = 6);

    /// <summary>Revenue breakdown theo từng store bao gồm royalty/net</summary>
    Task<List<StoreRevenueDto>>         GetFranchiseeRevenueByStoreAsync(Guid franchiseeId);
}
