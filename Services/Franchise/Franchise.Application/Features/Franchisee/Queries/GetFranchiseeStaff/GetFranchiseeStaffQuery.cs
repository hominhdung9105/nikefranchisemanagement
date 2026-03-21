using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.Franchisee.Queries.GetFranchiseeStaff;

public class GetFranchiseeStaffQuery : IRequest<ApiResponse<PagedResult<FranchiseeStaffResponse>>>
{
    public Guid FranchiseeId { get; set; }
    public StaffFilterDto Filter { get; set; } = new();

    public GetFranchiseeStaffQuery(Guid franchiseeId, StaffFilterDto filter)
    {
        FranchiseeId = franchiseeId;
        Filter = filter;
    }
}

public class GetFranchiseeStaffQueryHandler : IRequestHandler<GetFranchiseeStaffQuery, ApiResponse<PagedResult<FranchiseeStaffResponse>>>
{
    private readonly IFranchiseIntegrationService _integrationService;

    public GetFranchiseeStaffQueryHandler(IFranchiseIntegrationService integrationService)
    {
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<PagedResult<FranchiseeStaffResponse>>> Handle(GetFranchiseeStaffQuery request, CancellationToken cancellationToken)
    {
        var stores = await _integrationService.GetStoresByFranchiseeAsync(request.FranchiseeId);
        var storeIds = stores.Select(s => s.Id).ToList();

        if (!storeIds.Any())
        {
            var emptyPaged = ApplyPagination(Enumerable.Empty<FranchiseeStaffResponse>(), request.Filter.Page, request.Filter.PageSize);
            return ApiResponse<PagedResult<FranchiseeStaffResponse>>.Success(emptyPaged);
        }

        if (request.Filter.StoreId.HasValue)
        {
            if (!storeIds.Contains(request.Filter.StoreId.Value))
                return ApiResponse<PagedResult<FranchiseeStaffResponse>>.Fail(ResponseError.StoreNotBelongToFranchisee);
            storeIds = new List<Guid> { request.Filter.StoreId.Value };
        }

        var staffList = await _integrationService.GetStaffByStoresAsync(storeIds, request.Filter.Role);

        var projected = staffList.Select(s => new FranchiseeStaffResponse
        {
            UserId = s.UserId,
            FullName = s.Username,
            Email = s.Email,
            Role = s.Roles.FirstOrDefault() ?? "Staff",
            StoreId = s.StoreId,
            StoreName = stores.FirstOrDefault(st => st.Id == s.StoreId)?.Name ?? "Unknown",
            Status = s.Status
        });

        var paged = ApplyPagination(projected, request.Filter.Page, request.Filter.PageSize);
        return ApiResponse<PagedResult<FranchiseeStaffResponse>>.Success(paged);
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
