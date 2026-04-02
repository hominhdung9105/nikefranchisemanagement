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
        => await _context.Orders.AsNoTracking().ToListAsync();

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
        => await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Code == code);

    public async Task<Order.Domain.Entities.Order?> GetOrderWithDetailsAsync(Guid id)
        => await _context.Orders.AsNoTracking().Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);

    public async Task<IReadOnlyList<Order.Domain.Entities.Order>> GetOrdersByStoreIdAsync(Guid storeId)
        => await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Where(o => o.StoreId == storeId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

    public async Task<IReadOnlyList<Order.Domain.Entities.Order>> GetOrdersByStatusAsync(OrderStatus status)
        => await _context.Orders.AsNoTracking().Where(o => o.Status == status).OrderByDescending(o => o.CreatedAt).ToListAsync();

    public async Task<bool> ExistsByCodeAsync(string code)
        => await _context.Orders.AnyAsync(o => o.Code == code);

    public async Task<(decimal TotalAmount, decimal TotalRoyalty, decimal TotalNet)>
        GetFranchiseeRevenueSummaryAsync(Guid franchiseeId, DateTime startDate, DateTime endDate)
    {
        var summary = await _context.Orders
            .AsNoTracking()
            .Where(o => o.FranchiseeId == franchiseeId
                     && o.CreatedAt >= startDate
                     && o.CreatedAt < endDate
                     && o.PaymentStatus == PaymentStatus.Paid
                     && o.Status == OrderStatus.Delivered)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                TotalAmount = g.Sum(o => o.TotalAmount),
                TotalRoyalty = g.Sum(o => o.RoyaltyFee),
                TotalNet = g.Sum(o => o.NetRevenue)
            })
            .FirstOrDefaultAsync();

        return summary == null
            ? (0m, 0m, 0m)
            : (summary.TotalAmount, summary.TotalRoyalty, summary.TotalNet);
    }

    public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueWithRoyaltyAsync(Guid franchiseeId, int monthsBack)
    {
        var now = DateTime.UtcNow;
        var firstMonthUtc = new DateTime(now.Year, now.Month, 1);
        var cutoff = firstMonthUtc.AddMonths(-monthsBack + 1);

        var aggregates = await _context.Orders
            .AsNoTracking()
            .Where(o => o.FranchiseeId == franchiseeId
                     && o.CreatedAt >= cutoff
                     && o.PaymentStatus == PaymentStatus.Paid
                     && o.Status == OrderStatus.Delivered)
            .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
            .Select(g => new MonthlyRevenueDto
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                TotalAmount = g.Sum(o => o.TotalAmount),
                TotalRoyaltyFee = g.Sum(o => o.RoyaltyFee),
                TotalNetRevenue = g.Sum(o => o.NetRevenue)
            })
            .ToListAsync();

        var aggregateMap = aggregates.ToDictionary(x => (x.Year, x.Month));
        var result = new List<MonthlyRevenueDto>(monthsBack);

        for (int i = monthsBack - 1; i >= 0; i--)
        {
            var target = now.AddMonths(-i);
            var key = (target.Year, target.Month);

            result.Add(aggregateMap.TryGetValue(key, out var existing)
                ? existing
                : new MonthlyRevenueDto
                {
                    Year = key.Year,
                    Month = key.Month,
                    TotalAmount = 0m,
                    TotalRoyaltyFee = 0m,
                    TotalNetRevenue = 0m
                });
        }

        return result;
    }

    public async Task<List<StoreRevenueDto>> GetRevenueByStoreAsync(Guid franchiseeId, DateTime? from = null, DateTime? to = null)
    {
        var query = _context.Orders.AsNoTracking().Where(o => o.FranchiseeId == franchiseeId
            && o.PaymentStatus == PaymentStatus.Paid
            && o.Status == OrderStatus.Delivered);
        if (from.HasValue) query = query.Where(o => o.CreatedAt >= from.Value);
        if (to.HasValue)   query = query.Where(o => o.CreatedAt < to.Value);

        var rows = await query
            .GroupBy(o => o.StoreId)
            .Select(g => new StoreRevenueDto
            {
                StoreId = g.Key,
                StoreName = string.Empty,
                TotalAmount = g.Sum(o => o.TotalAmount),
                TotalRoyaltyFee = g.Sum(o => o.RoyaltyFee),
                TotalNetRevenue = g.Sum(o => o.NetRevenue)
            })
            .OrderByDescending(r => r.TotalAmount)
            .ToListAsync();

        return rows;
    }

    public async Task<decimal> GetFranchiseeRevenueAsync(Guid franchiseeId, DateTime startDate, DateTime endDate)
        => await _context.Orders
            .AsNoTracking()
            .Where(o => o.FranchiseeId == franchiseeId && o.CreatedAt >= startDate && o.CreatedAt < endDate
                && o.PaymentStatus == PaymentStatus.Paid && o.Status == OrderStatus.Delivered)
            .SumAsync(o => o.TotalAmount);

    public async Task<Dictionary<string, decimal>> GetMonthlyRevenueBreakdownAsync(Guid franchiseeId, int monthsBack)
    {
        var startDate = DateTime.UtcNow.AddMonths(-monthsBack);
        var monthlyTotals = await _context.Orders
            .AsNoTracking()
            .Where(o => o.FranchiseeId == franchiseeId && o.CreatedAt >= startDate
                && o.PaymentStatus == PaymentStatus.Paid && o.Status == OrderStatus.Delivered)
            .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                TotalAmount = g.Sum(o => o.TotalAmount)
            })
            .ToListAsync();

        return monthlyTotals.ToDictionary(
            x => $"{x.Year:D4}-{x.Month:D2}",
            x => x.TotalAmount);
    }
}
