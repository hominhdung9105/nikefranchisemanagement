using MediatR;
using Order.Application.DTOs;
using Order.Application.Interface.Repositories;

namespace Order.Application.Features.Orders.Queries;

public record GetStoreMetricsQuery(Guid StoreId) : IRequest<OrderMetricsDto>;

public class GetStoreMetricsQueryHandler : IRequestHandler<GetStoreMetricsQuery, OrderMetricsDto>
{
    private readonly IOrderRepository _orderRepository;

    public GetStoreMetricsQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderMetricsDto> Handle(GetStoreMetricsQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetOrdersByStoreIdAsync(request.StoreId);

        var now = DateTime.UtcNow;
        var todayStart = now.Date;
        var weekStart = todayStart.AddDays(-((int)todayStart.DayOfWeek + 6) % 7);
        var monthStart = new DateTime(now.Year, now.Month, 1);

        return new OrderMetricsDto
        {
            RevenueToday = orders.Where(o => o.CreatedAt >= todayStart).Sum(o => o.TotalAmount),
            RevenueThisWeek = orders.Where(o => o.CreatedAt >= weekStart).Sum(o => o.TotalAmount),
            RevenueThisMonth = orders.Where(o => o.CreatedAt >= monthStart).Sum(o => o.TotalAmount),
            TotalOrdersToday = orders.Count(o => o.CreatedAt >= todayStart),
            RecentOrders = orders.OrderByDescending(o => o.CreatedAt).Take(20).Select(o => new RecentOrderDto
            {
                OrderId = o.Id,
                OrderCode = o.Code,
                TotalAmount = o.TotalAmount,
                CreatedAt = o.CreatedAt
            }).ToList()
        };
    }
}

public record GetFranchiseeRevenueQuery(Guid FranchiseeId, string Period) : IRequest<FranchiseeRevenueDto>;

public class GetFranchiseeRevenueQueryHandler : IRequestHandler<GetFranchiseeRevenueQuery, FranchiseeRevenueDto>
{
    private readonly IOrderRepository _orderRepository;

    public GetFranchiseeRevenueQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<FranchiseeRevenueDto> Handle(GetFranchiseeRevenueQuery request, CancellationToken cancellationToken)
    {
        DateTime startDate;
        DateTime endDate;
        if (request.Period == "month")
        {
            var now = DateTime.UtcNow;
            startDate = new DateTime(now.Year, now.Month, 1);
            endDate = startDate.AddMonths(1);
        }
        else
        {
            var parts = request.Period.Split('-');
            if (parts.Length != 2 || !int.TryParse(parts[0], out var year) || !int.TryParse(parts[1], out var month))
                throw new ArgumentException("Invalid period format. Expected 'month' or 'yyyy-MM'");

            startDate = new DateTime(year, month, 1);
            endDate = startDate.AddMonths(1);
        }

        var (totalAmount, totalRoyalty, totalNet) = await _orderRepository.GetFranchiseeRevenueSummaryAsync(request.FranchiseeId, startDate, endDate);

        return new FranchiseeRevenueDto
        {
            TotalAmount = totalAmount,
            TotalRoyaltyFee = totalRoyalty,
            TotalNetRevenue = totalNet,
            Period = request.Period
        };
    }
}

public record GetFranchiseeMonthlyRevenueQuery(Guid FranchiseeId, int MonthsBack = 6) : IRequest<List<MonthlyRevenueDto>>;

public class GetFranchiseeMonthlyRevenueQueryHandler : IRequestHandler<GetFranchiseeMonthlyRevenueQuery, List<MonthlyRevenueDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetFranchiseeMonthlyRevenueQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<List<MonthlyRevenueDto>> Handle(GetFranchiseeMonthlyRevenueQuery request, CancellationToken cancellationToken)
        => await _orderRepository.GetMonthlyRevenueWithRoyaltyAsync(request.FranchiseeId, request.MonthsBack);
}

public record GetFranchiseeRevenueByStoreQuery(Guid FranchiseeId) : IRequest<List<StoreRevenueDto>>;

public class GetFranchiseeRevenueByStoreQueryHandler : IRequestHandler<GetFranchiseeRevenueByStoreQuery, List<StoreRevenueDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetFranchiseeRevenueByStoreQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<List<StoreRevenueDto>> Handle(GetFranchiseeRevenueByStoreQuery request, CancellationToken cancellationToken)
        => await _orderRepository.GetRevenueByStoreAsync(request.FranchiseeId);
}
