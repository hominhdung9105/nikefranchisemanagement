using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Franchisee.Queries.GetFranchiseeDashboardStats;

public class GetFranchiseeDashboardStatsQuery : IRequest<ApiResponse<FranchiseeDashboardResponse>>
{
    public Guid FranchiseeId { get; set; }

    public GetFranchiseeDashboardStatsQuery(Guid franchiseeId)
    {
        FranchiseeId = franchiseeId;
    }
}

public class GetFranchiseeDashboardStatsQueryHandler : IRequestHandler<GetFranchiseeDashboardStatsQuery, ApiResponse<FranchiseeDashboardResponse>>
{
    private readonly IRoyaltyTransactionRepository _royaltyRepo;
    private readonly IFranchiseIntegrationService _integrationService;

    public GetFranchiseeDashboardStatsQueryHandler(
        IRoyaltyTransactionRepository royaltyRepo,
        IFranchiseIntegrationService integrationService)
    {
        _royaltyRepo = royaltyRepo;
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<FranchiseeDashboardResponse>> Handle(GetFranchiseeDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var currentPeriod = DateTime.UtcNow.ToString("yyyy-MM");

        var totalRoyaltyFee = await _royaltyRepo.GetRoyaltyByFranchiseeAndPeriodAsync(request.FranchiseeId, currentPeriod);
        var grossRevenue = await _integrationService.GetFranchiseeRevenueAsync(request.FranchiseeId, currentPeriod);
        var operationalStoresCount = await _integrationService.GetOperationalStoresCountAsync(request.FranchiseeId);
        var pendingPurchaseOrdersCount = await _integrationService.GetPendingPurchaseOrdersCountAsync(request.FranchiseeId);
        var revenueByMonth = await _integrationService.GetMonthlyRevenueBreakdownAsync(request.FranchiseeId, 6);

        var response = new FranchiseeDashboardResponse
        {
            GrossRevenue = grossRevenue,
            TotalRoyaltyFee = totalRoyaltyFee,
            NetRevenue = grossRevenue - totalRoyaltyFee,
            OperationalStoresCount = operationalStoresCount,
            PendingPurchaseOrdersCount = pendingPurchaseOrdersCount,
            RevenueByMonth = revenueByMonth
        };

        return ApiResponse<FranchiseeDashboardResponse>.Success(response);
    }
}
