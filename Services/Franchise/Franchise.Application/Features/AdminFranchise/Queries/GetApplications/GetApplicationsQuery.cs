using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.AdminFranchise.Queries.GetApplications;

public class GetApplicationsQuery : IRequest<ApiResponse<PagedResult<ApplicationListResponse>>>
{
    public ApplicationFilterDto Filter { get; set; } = new();

    public GetApplicationsQuery(ApplicationFilterDto filter)
    {
        Filter = filter;
    }
}

public class GetApplicationsQueryHandler : IRequestHandler<GetApplicationsQuery, ApiResponse<PagedResult<ApplicationListResponse>>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public GetApplicationsQueryHandler(IFranchiseApplicationRepository applicationRepo)
    {
        _applicationRepo = applicationRepo;
    }

    public async Task<ApiResponse<PagedResult<ApplicationListResponse>>> Handle(GetApplicationsQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await _applicationRepo.GetApplicationsAsync(request.Filter);

        var items = pagedResult.Items.Select(a => new ApplicationListResponse
        {
            Id = a.Id,
            Code = a.Code,
            FullName = a.FullName,
            Email = a.Email,
            PhoneNumber = a.PhoneNumber,
            PreferredRegion = a.PreferredRegion,
            Status = a.Status.ToString(),
            CreatedAt = a.CreatedAt
        });

        var result = new PagedResult<ApplicationListResponse>
        {
            Items = items,
            TotalCount = pagedResult.TotalCount,
            Page = pagedResult.Page,
            PageSize = pagedResult.PageSize
        };

        return ApiResponse<PagedResult<ApplicationListResponse>>.Success(result);
    }
}
