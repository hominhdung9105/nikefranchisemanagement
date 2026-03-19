using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Consultant.Queries.GetConsultantDashboardStats;

public class GetConsultantDashboardStatsQuery : IRequest<ApiResponse<ConsultantDashboardResponse>>
{
    public Guid ConsultantId { get; set; }
    public ApplicationFilterDto Filter { get; set; } = new();

    public GetConsultantDashboardStatsQuery(Guid consultantId, ApplicationFilterDto filter)
    {
        ConsultantId = consultantId;
        Filter = filter;
    }
}

public class GetConsultantDashboardStatsQueryHandler : IRequestHandler<GetConsultantDashboardStatsQuery, ApiResponse<ConsultantDashboardResponse>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public GetConsultantDashboardStatsQueryHandler(IFranchiseApplicationRepository applicationRepo)
    {
        _applicationRepo = applicationRepo;
    }

    public async Task<ApiResponse<ConsultantDashboardResponse>> Handle(GetConsultantDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var pagedApps = await _applicationRepo.GetApplicationsByConsultantIdAsync(request.ConsultantId, request.Filter);

        var totalApplications = pagedApps.TotalCount;
        var successfulApplications = pagedApps.Items
            .Count(x => x.Status == ApplicationStatus.Contracted);
        var pendingAppointments = pagedApps.Items
            .Count(x => x.Status == ApplicationStatus.AppointmentScheduled);

        var workloadSummaryItems = pagedApps.Items
            .Select(x => new ConsultantWorkloadItem
            {
                ApplicationId = x.Id,
                Code = x.Code,
                FullName = x.FullName,
                Status = x.Status.ToString(),
                Region = x.PreferredRegion,
                AssignedAt = x.AssignedAt
            });

        var response = new ConsultantDashboardResponse
        {
            TotalApplications = totalApplications,
            SuccessfulApplications = successfulApplications,
            PendingAppointments = pendingAppointments,
            WorkloadSummary = new PagedResult<ConsultantWorkloadItem>
            {
                Items = workloadSummaryItems,
                TotalCount = pagedApps.TotalCount,
                Page = pagedApps.Page,
                PageSize = pagedApps.PageSize
            }
        };

        return ApiResponse<ConsultantDashboardResponse>.Success(response);
    }
}
