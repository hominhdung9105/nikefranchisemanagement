using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Consultant.Queries.GetMyApplications;

public class GetMyApplicationsQuery : IRequest<ApiResponse<PagedResult<ConsultantMyApplicationItemResponse>>>
{
    public Guid ConsultantId { get; set; }
    public ApplicationFilterDto Filter { get; set; } = new();

    public GetMyApplicationsQuery(Guid consultantId, ApplicationFilterDto filter)
    {
        ConsultantId = consultantId;
        Filter = filter;
    }
}

public class GetMyApplicationsQueryHandler : IRequestHandler<GetMyApplicationsQuery, ApiResponse<PagedResult<ConsultantMyApplicationItemResponse>>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public GetMyApplicationsQueryHandler(IFranchiseApplicationRepository applicationRepo)
    {
        _applicationRepo = applicationRepo;
    }

    public async Task<ApiResponse<PagedResult<ConsultantMyApplicationItemResponse>>> Handle(GetMyApplicationsQuery request, CancellationToken cancellationToken)
    {
        var pagedApplications = await _applicationRepo.GetApplicationsByConsultantIdAsync(request.ConsultantId, request.Filter);

        var items = pagedApplications.Items.Select(x => new ConsultantMyApplicationItemResponse
        {
            ApplicationId = x.Id,
            Code = x.Code,
            FullName = x.FullName,
            Region = x.PreferredRegion,
            Status = x.Status.ToString(),
            AssignedAt = x.AssignedAt
        });

        var result = new PagedResult<ConsultantMyApplicationItemResponse>
        {
            Items = items,
            TotalCount = pagedApplications.TotalCount,
            Page = pagedApplications.Page,
            PageSize = pagedApplications.PageSize
        };

        return ApiResponse<PagedResult<ConsultantMyApplicationItemResponse>>.Success(result);
    }
}
