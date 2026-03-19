using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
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

    public GetFranchiseesQueryHandler(IFranchiseeRepository franchiseeRepo)
    {
        _franchiseeRepo = franchiseeRepo;
    }

    public async Task<ApiResponse<PagedResult<FranchiseeListResponse>>> Handle(GetFranchiseesQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await _franchiseeRepo.GetFranchiseesAsync(request.Filter);

        var items = pagedResult.Items.Select(f => new FranchiseeListResponse
        {
            Id = f.Id,
            FullName = f.FullName,
            Email = f.Email,
            Status = f.Status.ToString(),
            RoyaltyRate = f.Contracts?
                .FirstOrDefault(c => c.Status == ContractStatus.FullySigned)?.RoyaltyRate,
            TotalStores = 0 // Cross-service: would need Inventory Service call later if using event sourcing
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
