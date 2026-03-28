using Order.Application.DTOs;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Application.Interface.Repositories;

public interface IOrderRepository
{
    Task<Order.Domain.Entities.Order?>              GetByIdAsync(Guid id);
    Task<IReadOnlyList<Order.Domain.Entities.Order>> GetAllAsync();
    Task<Order.Domain.Entities.Order>               AddAsync(Order.Domain.Entities.Order entity);
    Task                                             UpdateAsync(Order.Domain.Entities.Order entity);
    Task                                             DeleteAsync(Order.Domain.Entities.Order entity);
    Task<Order.Domain.Entities.Order?>              GetByCodeAsync(string code);
    Task<Order.Domain.Entities.Order?>              GetOrderWithDetailsAsync(Guid id);
    Task<IReadOnlyList<Order.Domain.Entities.Order>> GetOrdersByStoreIdAsync(Guid storeId);
    Task<IReadOnlyList<Order.Domain.Entities.Order>> GetOrdersByStatusAsync(OrderStatus status);
    Task<bool>    ExistsByCodeAsync(string code);

    // ── Revenue queries ──────────────────────────────────────────────────────
    /// <summary>Tổng revenue (amount + royalty + net) trong khoảng ngày</summary>
    Task<(decimal TotalAmount, decimal TotalRoyalty, decimal TotalNet)>
        GetFranchiseeRevenueSummaryAsync(Guid franchiseeId, DateTime startDate, DateTime endDate);

    /// <summary>Revenue theo từng tháng gồm cả royalty/net</summary>
    Task<List<MonthlyRevenueDto>> GetMonthlyRevenueWithRoyaltyAsync(Guid franchiseeId, int monthsBack);

    /// <summary>Revenue breakdown theo từng store (amount + royalty + net)</summary>
    Task<List<StoreRevenueDto>> GetRevenueByStoreAsync(Guid franchiseeId, DateTime? from = null, DateTime? to = null);

    // ── Legacy ──────────────────────────────────────────────────────────────
    Task<decimal> GetFranchiseeRevenueAsync(Guid franchiseeId, DateTime startDate, DateTime endDate);
    Task<Dictionary<string, decimal>> GetMonthlyRevenueBreakdownAsync(Guid franchiseeId, int monthsBack);
}
