using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Consultant.Queries.GetApplicationPool;

public class GetApplicationPoolQuery : IRequest<ApiResponse<PagedResult<ApplicationPoolItemResponse>>>
{
    public ApplicationPoolFilterDto Filter { get; set; } = new();

    public GetApplicationPoolQuery(ApplicationPoolFilterDto filter)
    {
        Filter = filter;
    }
}

public class GetApplicationPoolQueryHandler : IRequestHandler<GetApplicationPoolQuery, ApiResponse<PagedResult<ApplicationPoolItemResponse>>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public GetApplicationPoolQueryHandler(IFranchiseApplicationRepository applicationRepo)
    {
        _applicationRepo = applicationRepo;
    }

    public async Task<ApiResponse<PagedResult<ApplicationPoolItemResponse>>> Handle(GetApplicationPoolQuery request, CancellationToken cancellationToken)
    {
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
