using Microsoft.EntityFrameworkCore;
using Order.Application.DTOs;
using Order.Application.Interface.Repositories;
using Order.Domain.Enums;
using Order.Infrastructure.Persistence;

namespace Order.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _context;

    public OrderRepository(OrderDbContext context) => _context = context;

    public async Task<Order.Domain.Entities.Order?> GetByIdAsync(Guid id)
        => await _context.Orders.FindAsync(id);

    public async Task<IReadOnlyList<Order.Domain.Entities.Order>> GetAllAsync()
        => await _context.Orders.ToListAsync();

    public async Task<Order.Domain.Entities.Order> AddAsync(Order.Domain.Entities.Order entity)
    {
        await _context.Orders.AddAsync(entity);
        return entity;
    }

    public async Task UpdateAsync(Order.Domain.Entities.Order entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Order.Domain.Entities.Order entity)
    {
        _context.Orders.Remove(entity);
        await Task.CompletedTask;
    }

    public async Task<Order.Domain.Entities.Order?> GetByCodeAsync(string code)
        => await _context.Orders.FirstOrDefaultAsync(o => o.Code == code);

    public async Task<Order.Domain.Entities.Order?> GetOrderWithDetailsAsync(Guid id)
        => await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);

    public async Task<IReadOnlyList<Order.Domain.Entities.Order>> GetOrdersByStoreIdAsync(Guid storeId)
        => await _context.Orders.Where(o => o.StoreId == storeId).OrderByDescending(o => o.CreatedAt).ToListAsync();

    public async Task<IReadOnlyList<Order.Domain.Entities.Order>> GetOrdersByStatusAsync(OrderStatus status)
        => await _context.Orders.Where(o => o.Status == status).OrderByDescending(o => o.CreatedAt).ToListAsync();

    public async Task<bool> ExistsByCodeAsync(string code)
        => await _context.Orders.AnyAsync(o => o.Code == code);

    // ── Revenue queries ──────────────────────────────────────────────────────

    public async Task<(decimal TotalAmount, decimal TotalRoyalty, decimal TotalNet)>
        GetFranchiseeRevenueSummaryAsync(Guid franchiseeId, DateTime startDate, DateTime endDate)
    {
        var rows = await _context.Orders
            .Where(o => o.FranchiseeId == franchiseeId
                     && o.CreatedAt >= startDate
                     && o.CreatedAt < endDate
                     && o.PaymentStatus == PaymentStatus.Paid
                     && o.Status == OrderStatus.Delivered)
            .Select(o => new { o.TotalAmount, o.RoyaltyFee, o.NetRevenue })
            .ToListAsync();

        return (
            rows.Sum(r => r.TotalAmount),
            rows.Sum(r => r.RoyaltyFee),
            rows.Sum(r => r.NetRevenue)
        );
    }

    public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueWithRoyaltyAsync(Guid franchiseeId, int monthsBack)
    {
        var cutoff = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-monthsBack + 1);

        var rows = await _context.Orders
            .Where(o => o.FranchiseeId == franchiseeId && o.CreatedAt >= cutoff
                     && o.PaymentStatus == PaymentStatus.Paid
                     && o.Status == OrderStatus.Delivered)
            .Select(o => new { o.CreatedAt, o.TotalAmount, o.RoyaltyFee, o.NetRevenue })
            .ToListAsync();

        // Build full 6-month list (kể cả tháng chưa có đơn)
        var result = new List<MonthlyRevenueDto>();
        for (int i = monthsBack - 1; i >= 0; i--)
        {
            var target = DateTime.UtcNow.AddMonths(-i);
            var yr = target.Year;
            var mo = target.Month;
            var group = rows.Where(r => r.CreatedAt.Year == yr && r.CreatedAt.Month == mo);

            result.Add(new MonthlyRevenueDto
            {
                Year            = yr,
                Month           = mo,
                TotalAmount     = group.Sum(r => r.TotalAmount),
                TotalRoyaltyFee = group.Sum(r => r.RoyaltyFee),
                TotalNetRevenue = group.Sum(r => r.NetRevenue)
            });
        }
        return result;
    }

    public async Task<List<StoreRevenueDto>> GetRevenueByStoreAsync(Guid franchiseeId, DateTime? from = null, DateTime? to = null)
    {
        var query = _context.Orders.Where(o => o.FranchiseeId == franchiseeId
            && o.PaymentStatus == PaymentStatus.Paid
            && o.Status == OrderStatus.Delivered);
        if (from.HasValue) query = query.Where(o => o.CreatedAt >= from.Value);
        if (to.HasValue)   query = query.Where(o => o.CreatedAt < to.Value);

        var rows = await query
            .GroupBy(o => o.StoreId)
            .Select(g => new StoreRevenueDto
            {
                StoreId         = g.Key,
                StoreName       = string.Empty,   // sẽ enrich phía service nếu cần
                TotalAmount     = g.Sum(o => o.TotalAmount),
                TotalRoyaltyFee = g.Sum(o => o.RoyaltyFee),
                TotalNetRevenue = g.Sum(o => o.NetRevenue)
            })
            .OrderByDescending(r => r.TotalAmount)
            .ToListAsync();

        return rows;
    }

    // ── Legacy ───────────────────────────────────────────────────────────────
    public async Task<decimal> GetFranchiseeRevenueAsync(Guid franchiseeId, DateTime startDate, DateTime endDate)
        => await _context.Orders
            .Where(o => o.FranchiseeId == franchiseeId && o.CreatedAt >= startDate && o.CreatedAt < endDate
                && o.PaymentStatus == PaymentStatus.Paid && o.Status == OrderStatus.Delivered)
            .SumAsync(o => o.TotalAmount);

    public async Task<Dictionary<string, decimal>> GetMonthlyRevenueBreakdownAsync(Guid franchiseeId, int monthsBack)
    {
        var startDate = DateTime.UtcNow.AddMonths(-monthsBack);
        var orders    = await _context.Orders
            .Where(o => o.FranchiseeId == franchiseeId && o.CreatedAt >= startDate
                && o.PaymentStatus == PaymentStatus.Paid && o.Status == OrderStatus.Delivered)
            .ToListAsync();

        return orders
            .GroupBy(o => o.CreatedAt.ToString("yyyy-MM"))
            .ToDictionary(g => g.Key, g => g.Sum(o => o.TotalAmount));
    }
}

