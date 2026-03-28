using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;

namespace Inventory.Application.Features.Admin.Queries.CountOperationalStores;

public record CountOperationalStoresQuery(Guid FranchiseeId)
    : IRequest<ApiResponse<StoreCountResponse>>;

public class CountOperationalStoresQueryHandler : IRequestHandler<CountOperationalStoresQuery, ApiResponse<StoreCountResponse>>
{
    private readonly IStoreRepository _storeRepo;

    public CountOperationalStoresQueryHandler(IStoreRepository storeRepo) => _storeRepo = storeRepo;

    public async Task<ApiResponse<StoreCountResponse>> Handle(CountOperationalStoresQuery query, CancellationToken cancellationToken)
    {
        var count = await _storeRepo.CountOperationalByFranchiseeAsync(query.FranchiseeId);
        return ApiResponse<StoreCountResponse>.Success(new StoreCountResponse { Count = count });
    }
}
