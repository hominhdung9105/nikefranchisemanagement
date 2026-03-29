using MediatR;
using Order.Application.DTOs;
using Order.Application.Interface.Repositories;
using Order.Domain.Enums;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Order.Application.Features.Orders.Queries;

public record GetStoreMetricsQuery(Guid StoreId) : IRequest<ApiResponse<OrderMetricsDto>>;

public class GetStoreMetricsQueryHandler : IRequestHandler<GetStoreMetricsQuery, ApiResponse<OrderMetricsDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetStoreMetricsQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ApiResponse<OrderMetricsDto>> Handle(GetStoreMetricsQuery request, CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        var orders = await _orderRepository.GetOrdersByStoreIdAsync(request.StoreId);
        var completed = orders.Where(o => o.PaymentStatus == PaymentStatus.Paid && o.Status == OrderStatus.Delivered).ToList();

        var now = DateTime.UtcNow;
        var todayStart = now.Date;
        var weekStart = todayStart.AddDays(-((int)todayStart.DayOfWeek + 6) % 7);
        var monthStart = new DateTime(now.Year, now.Month, 1);

        return ApiResponse<OrderMetricsDto>.Success(new OrderMetricsDto
        {
            RevenueToday = completed.Where(o => o.CreatedAt >= todayStart).Sum(o => o.TotalAmount),
            RevenueThisWeek = completed.Where(o => o.CreatedAt >= weekStart).Sum(o => o.TotalAmount),
            RevenueThisMonth = completed.Where(o => o.CreatedAt >= monthStart).Sum(o => o.TotalAmount),
            TotalOrdersToday = completed.Count(o => o.CreatedAt >= todayStart),
            RecentOrders = orders.OrderByDescending(o => o.CreatedAt).Take(20).Select(o => new RecentOrderDto
            {
                OrderId = o.Id,
                OrderCode = o.Code,
                TotalAmount = o.TotalAmount,
                CreatedAt = o.CreatedAt
            }).ToList()
        });
    }
}

public record GetFranchiseeRevenueQuery(Guid FranchiseeId, string Period) : IRequest<ApiResponse<FranchiseeRevenueDto>>;

public class GetFranchiseeRevenueQueryHandler : IRequestHandler<GetFranchiseeRevenueQuery, ApiResponse<FranchiseeRevenueDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetFranchiseeRevenueQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ApiResponse<FranchiseeRevenueDto>> Handle(GetFranchiseeRevenueQuery request, CancellationToken cancellationToken)
    {
        if (request.FranchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeIdRequired);

        if (string.IsNullOrWhiteSpace(request.Period))
            throw new ApiException(ResponseError.PeriodRequired);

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
                throw new ApiException(ResponseError.InvalidPeriodFormat);

            startDate = new DateTime(year, month, 1);
            endDate = startDate.AddMonths(1);
        }

        var (totalAmount, totalRoyalty, totalNet) = await _orderRepository.GetFranchiseeRevenueSummaryAsync(request.FranchiseeId, startDate, endDate);

        return ApiResponse<FranchiseeRevenueDto>.Success(new FranchiseeRevenueDto
        {
            TotalAmount = totalAmount,
            TotalRoyaltyFee = totalRoyalty,
            TotalNetRevenue = totalNet,
            Period = request.Period
        });
    }
}

public record GetFranchiseeMonthlyRevenueQuery(Guid FranchiseeId, int MonthsBack = 6)
    : IRequest<ApiResponse<List<MonthlyRevenueDto>>>;

public class GetFranchiseeMonthlyRevenueQueryHandler
    : IRequestHandler<GetFranchiseeMonthlyRevenueQuery, ApiResponse<List<MonthlyRevenueDto>>>
{
    private readonly IOrderRepository _orderRepository;

    public GetFranchiseeMonthlyRevenueQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ApiResponse<List<MonthlyRevenueDto>>> Handle(GetFranchiseeMonthlyRevenueQuery request, CancellationToken cancellationToken)
    {
        if (request.FranchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeIdRequired);

        return ApiResponse<List<MonthlyRevenueDto>>.Success(
            await _orderRepository.GetMonthlyRevenueWithRoyaltyAsync(request.FranchiseeId, request.MonthsBack));
    }
}

public record GetFranchiseeRevenueByStoreQuery(Guid FranchiseeId) : IRequest<ApiResponse<List<StoreRevenueDto>>>;

public class GetFranchiseeRevenueByStoreQueryHandler
    : IRequestHandler<GetFranchiseeRevenueByStoreQuery, ApiResponse<List<StoreRevenueDto>>>
{
    private readonly IOrderRepository _orderRepository;

    public GetFranchiseeRevenueByStoreQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ApiResponse<List<StoreRevenueDto>>> Handle(GetFranchiseeRevenueByStoreQuery request, CancellationToken cancellationToken)
    {
        if (request.FranchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeIdRequired);

        return ApiResponse<List<StoreRevenueDto>>.Success(
            await _orderRepository.GetRevenueByStoreAsync(request.FranchiseeId));
    }
}
