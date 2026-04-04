using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.AdminFranchise.Queries.GetFranchisees;

public class GetFranchiseesQuery : IRequest<ApiResponse<PagedResult<FranchiseeListResponse>>>
{
    public FranchiseeFilterDto Filter { get; set; } = new();

    public GetFranchiseesQuery(FranchiseeFilterDto filter)
    {
        Filter = filter;
    }
}

public class GetFranchiseesQueryHandler : IRequestHandler<GetFranchiseesQuery, ApiResponse<PagedResult<FranchiseeListResponse>>>
{
    private readonly IFranchiseeRepository _franchiseeRepo;
    private readonly IFranchiseIntegrationService _integrationService;

    public GetFranchiseesQueryHandler(
        IFranchiseeRepository franchiseeRepo,
        IFranchiseIntegrationService integrationService)
    {
        _franchiseeRepo = franchiseeRepo;
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<PagedResult<FranchiseeListResponse>>> Handle(GetFranchiseesQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await _franchiseeRepo.GetFranchiseesAsync(request.Filter);

        // Priority: FullySigned > FranchiseeSigned > Sent > Drafted
        // Avoids returning null RoyaltyRate for franchisees whose contract isn't yet fully co-signed
        var activeStatuses = new[]
        {
            ContractStatus.FullySigned,
            ContractStatus.FranchiseeSigned,
            ContractStatus.Sent,
            ContractStatus.Drafted
        };

        // Fetch store counts from Inventory Service in one batch call for all franchisees on this page
        var storeCountMap = await _integrationService.GetOperationalStoresCountMapAsync(
            pagedResult.Items.Select(f => f.Id).Distinct().ToList());

        var items = pagedResult.Items.Select((f, i) => new FranchiseeListResponse
        {
            Id = f.Id,
            FullName = f.FullName,
            Email = f.Email,
            Status = f.Status.ToString(),
            RoyaltyRate = f.Contracts?
                .Where(c => activeStatuses.Contains(c.Status))
                .OrderBy(c => Array.IndexOf(activeStatuses, c.Status))
                .FirstOrDefault()?.RoyaltyRate,
            TotalStores = storeCountMap.GetValueOrDefault(f.Id, 0)
        });

        var result = new PagedResult<FranchiseeListResponse>
        {
            Items = items,
            TotalCount = pagedResult.TotalCount,
            Page = pagedResult.Page,
            PageSize = pagedResult.PageSize
        };

        return ApiResponse<PagedResult<FranchiseeListResponse>>.Success(result);
    }
}
