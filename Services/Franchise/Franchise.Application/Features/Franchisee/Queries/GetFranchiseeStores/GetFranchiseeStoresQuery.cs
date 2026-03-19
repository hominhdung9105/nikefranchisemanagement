using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Franchisee.Queries.GetFranchiseeStores;

public class GetFranchiseeStoresQuery : IRequest<ApiResponse<PagedResult<FranchiseeStoreResponse>>>
{
    public Guid FranchiseeId { get; set; }
    public StoreFilterDto Filter { get; set; } = new();

    public GetFranchiseeStoresQuery(Guid franchiseeId, StoreFilterDto filter)
    {
        FranchiseeId = franchiseeId;
        Filter = filter;
    }
}

public class GetFranchiseeStoresQueryHandler : IRequestHandler<GetFranchiseeStoresQuery, ApiResponse<PagedResult<FranchiseeStoreResponse>>>
{
    private readonly IFranchiseIntegrationService _integrationService;

    public GetFranchiseeStoresQueryHandler(IFranchiseIntegrationService integrationService)
    {
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<PagedResult<FranchiseeStoreResponse>>> Handle(GetFranchiseeStoresQuery request, CancellationToken cancellationToken)
    {
        var stores = await _integrationService.GetStoresByFranchiseeAsync(request.FranchiseeId);

        IEnumerable<StoreInfoDto> query = stores;

        if (!string.IsNullOrWhiteSpace(request.Filter.Status))
        {
            query = query.Where(s => s.Status.Equals(request.Filter.Status, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(request.Filter.Search))
        {
            var search = request.Filter.Search.Trim();
            query = query.Where(s => s.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var projected = query.Select(s => new FranchiseeStoreResponse
        {
            Id = s.Id,
            Name = s.Name,
            Status = s.Status,
            ManagerName = "N/A"
        });

        var paged = ApplyPagination(projected, request.Filter.Page, request.Filter.PageSize);
        return ApiResponse<PagedResult<FranchiseeStoreResponse>>.Success(paged);
    }

    private static PagedResult<T> ApplyPagination<T>(IEnumerable<T> source, int page, int pageSize)
    {
        var normalizedPage = page <= 0 ? 1 : page;
        var normalizedPageSize = pageSize <= 0 ? 20 : pageSize;

        var totalCount = source.Count();
        var items = source
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .ToList();

        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = normalizedPage,
            PageSize = normalizedPageSize
        };
    }
}
