using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Consultant.Queries.GetApplicationPool;

public class GetApplicationPoolQuery : IRequest<ApiResponse<PagedResult<ApplicationPoolItemResponse>>>
{
    public ApplicationPoolFilterDto Filter { get; set; } = new();
    public Guid ConsultantId { get; set; }

    public GetApplicationPoolQuery(Guid consultantId, ApplicationPoolFilterDto filter)
    {
        ConsultantId = consultantId;
        Filter = filter;
    }
}

public class GetApplicationPoolQueryHandler : IRequestHandler<GetApplicationPoolQuery, ApiResponse<PagedResult<ApplicationPoolItemResponse>>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IProfileServiceClient _profileServiceClient;

    public GetApplicationPoolQueryHandler(
        IFranchiseApplicationRepository applicationRepo,
        IProfileServiceClient profileServiceClient)
    {
        _applicationRepo = applicationRepo;
        _profileServiceClient = profileServiceClient;
    }

    public async Task<ApiResponse<PagedResult<ApplicationPoolItemResponse>>> Handle(GetApplicationPoolQuery request, CancellationToken cancellationToken)
    {
        var profile = await _profileServiceClient.GetConsultantProfileAsync(request.ConsultantId, cancellationToken);

        if (profile == null || !profile.IsActive)
            return ApiResponse<PagedResult<ApplicationPoolItemResponse>>.Success(new PagedResult<ApplicationPoolItemResponse>());

        request.Filter.Region = profile.Region;

        var pagedApplications = await _applicationRepo.GetUnassignedApplicationsAsync(request.Filter);

        var items = pagedApplications.Items.Select(x => new ApplicationPoolItemResponse
        {
            Id = x.Id,
            Code = x.Code,
            FullName = x.FullName,
            Region = x.PreferredRegion,
            Status = x.Status.ToString(),
            CreatedAt = x.CreatedAt
        });

        var result = new PagedResult<ApplicationPoolItemResponse>
        {
            Items = items,
            TotalCount = pagedApplications.TotalCount,
            Page = pagedApplications.Page,
            PageSize = pagedApplications.PageSize
        };

        return ApiResponse<PagedResult<ApplicationPoolItemResponse>>.Success(result);
    }
}
