using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;

namespace Inventory.Application.Features.Admin.Queries.GetStoresByFranchisee;

public record GetStoresByFranchiseeQuery(Guid FranchiseeId)
    : IRequest<ApiResponse<List<StoreResponse>>>;

public class GetStoresByFranchiseeQueryHandler : IRequestHandler<GetStoresByFranchiseeQuery, ApiResponse<List<StoreResponse>>>
{
    private readonly IStoreRepository _storeRepo;

    public GetStoresByFranchiseeQueryHandler(IStoreRepository storeRepo) => _storeRepo = storeRepo;

    public async Task<ApiResponse<List<StoreResponse>>> Handle(GetStoresByFranchiseeQuery query, CancellationToken cancellationToken)
    {
        var stores = await _storeRepo.GetByFranchiseeIdAsync(query.FranchiseeId);
        return ApiResponse<List<StoreResponse>>.Success(stores.Select(s => s.ToResponse()).ToList());
    }
}
