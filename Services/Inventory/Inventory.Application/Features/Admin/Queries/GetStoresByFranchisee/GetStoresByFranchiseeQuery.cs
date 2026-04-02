using Inventory.Application.Common.Interfaces;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Inventory.Application.Features.Admin.Queries.GetStoresByFranchisee;

public record GetStoresByFranchiseeQuery(Guid FranchiseeId, PaginationRequest? Request = null)
    : IRequest<ApiResponse<PagedResult<StoreResponse>>>;

public class GetStoresByFranchiseeQueryHandler : IRequestHandler<GetStoresByFranchiseeQuery, ApiResponse<PagedResult<StoreResponse>>>
{
    private readonly IStoreRepository _storeRepo;

    public GetStoresByFranchiseeQueryHandler(IStoreRepository storeRepo) => _storeRepo = storeRepo;

    public async Task<ApiResponse<PagedResult<StoreResponse>>> Handle(GetStoresByFranchiseeQuery query, CancellationToken cancellationToken)
    {
        var pagination = query.Request ?? new PaginationRequest();
        var stores = await _storeRepo.GetByFranchiseeIdAsync(query.FranchiseeId);
        var result = stores
            .Select(s => s.ToResponse())
            .OrderByDescending(s => s.CreatedAt)
            .ToPagedResult(pagination.Page, pagination.PageSize);

        return ApiResponse<PagedResult<StoreResponse>>.Success(result);
    }
}
