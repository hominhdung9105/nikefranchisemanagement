using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.AdminFranchise.Queries.GetDashboard;

public class GetDashboardQuery : IRequest<ApiResponse<DashboardResponse>>
{
}

public class GetDashboardQueryHandler : IRequestHandler<GetDashboardQuery, ApiResponse<DashboardResponse>>
{
    private readonly IFranchiseeRepository _franchiseeRepo;
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IRoyaltyTransactionRepository _royaltyRepo;

    public GetDashboardQueryHandler(
        IFranchiseeRepository franchiseeRepo,
        IFranchiseApplicationRepository applicationRepo,
        IRoyaltyTransactionRepository royaltyRepo)
    {
        _franchiseeRepo = franchiseeRepo;
        _applicationRepo = applicationRepo;
        _royaltyRepo = royaltyRepo;
    }

    public async Task<ApiResponse<DashboardResponse>> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var activeFranchisees = await _franchiseeRepo.CountByStatusAsync(FranchiseeStatus.Active);
        var pendingApplications = await _applicationRepo.CountByStatusAsync(ApplicationStatus.Submitted);

        var currentPeriod = DateTime.UtcNow.ToString("yyyy-MM");
        var totalRoyalty = await _royaltyRepo.GetTotalRoyaltyByPeriodAsync(currentPeriod);

        var response = new DashboardResponse
        {
            TotalActiveFranchisees = activeFranchisees,
            TotalPendingApplications = pendingApplications,
            TotalRoyaltyThisMonth = totalRoyalty
        };

        return ApiResponse<DashboardResponse>.Success(response);
    }
}
