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

public record CountOperationalStoresByFranchiseesQuery(IReadOnlyCollection<Guid> FranchiseeIds)
    : IRequest<ApiResponse<IReadOnlyList<FranchiseeStoreCountResponse>>>;

public class CountOperationalStoresByFranchiseesQueryHandler
    : IRequestHandler<CountOperationalStoresByFranchiseesQuery, ApiResponse<IReadOnlyList<FranchiseeStoreCountResponse>>>
{
    private readonly IStoreRepository _storeRepo;

    public CountOperationalStoresByFranchiseesQueryHandler(IStoreRepository storeRepo) => _storeRepo = storeRepo;

    public async Task<ApiResponse<IReadOnlyList<FranchiseeStoreCountResponse>>> Handle(
        CountOperationalStoresByFranchiseesQuery query,
        CancellationToken cancellationToken)
    {
        var countMap = await _storeRepo.CountOperationalByFranchiseesAsync(query.FranchiseeIds);

        var result = query.FranchiseeIds
            .Distinct()
            .Select(franchiseeId => new FranchiseeStoreCountResponse
            {
                FranchiseeId = franchiseeId,
                Count = countMap.GetValueOrDefault(franchiseeId, 0)
            })
            .ToList();

        return ApiResponse<IReadOnlyList<FranchiseeStoreCountResponse>>.Success(result);
    }
}

public class CountOperationalStoresByFranchiseesRequest
{
    public List<Guid> FranchiseeIds { get; set; } = new();
}

public class FranchiseeStoreCountResponse
{
    public Guid FranchiseeId { get; set; }
    public int Count { get; set; }
}