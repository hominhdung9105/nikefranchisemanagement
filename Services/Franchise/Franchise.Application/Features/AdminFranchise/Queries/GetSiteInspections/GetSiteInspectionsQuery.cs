using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.AdminFranchise.Queries.GetSiteInspections;

public class GetSiteInspectionsQuery : IRequest<ApiResponse<PagedResult<SiteInspectionListResponse>>>
{
    public SiteInspectionFilterDto Filter { get; set; } = new();

    public GetSiteInspectionsQuery(SiteInspectionFilterDto filter)
    {
        Filter = filter;
    }
}

public class GetSiteInspectionsQueryHandler : IRequestHandler<GetSiteInspectionsQuery, ApiResponse<PagedResult<SiteInspectionListResponse>>>
{
    private readonly ISiteInspectionRepository _siteInspectionRepo;

    public GetSiteInspectionsQueryHandler(ISiteInspectionRepository siteInspectionRepo)
    {
        _siteInspectionRepo = siteInspectionRepo;
    }

    public async Task<ApiResponse<PagedResult<SiteInspectionListResponse>>> Handle(GetSiteInspectionsQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await _siteInspectionRepo.GetSiteInspectionsAsync(request.Filter);

        var items = pagedResult.Items.Select(si => new SiteInspectionListResponse
        {
            Id = si.Id,
            ApplicationId = si.ApplicationId,
            ApplicationCode = si.Application?.Code ?? string.Empty,
            ApplicantName = si.Application?.FullName ?? string.Empty,
            Region = si.Region,
            Area = si.Area,
            InspectionDate = si.InspectionDate,
            InspectedBy = si.InspectedBy,
            Status = si.Status.ToString(),
            CreatedAt = si.CreatedAt
        });

        var result = new PagedResult<SiteInspectionListResponse>
        {
            Items = items,
            TotalCount = pagedResult.TotalCount,
            Page = pagedResult.Page,
            PageSize = pagedResult.PageSize
        };

        return ApiResponse<PagedResult<SiteInspectionListResponse>>.Success(result);
    }
}
