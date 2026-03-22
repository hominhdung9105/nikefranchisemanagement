using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;

namespace Inventory.Application.Features.Inventory.Queries.GetStoresByVariantIds;

public record GetStoresByVariantIdsQuery(IEnumerable<Guid> VariantIds)
    : IRequest<ApiResponse<IReadOnlyList<VariantStoresResponse>>>;

public class GetStoresByVariantIdsQueryHandler : IRequestHandler<GetStoresByVariantIdsQuery, ApiResponse<IReadOnlyList<VariantStoresResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStoresByVariantIdsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IReadOnlyList<VariantStoresResponse>>> Handle(GetStoresByVariantIdsQuery query, CancellationToken cancellationToken)
    {
        var inventories = await _unitOfWork.StoreInventories.GetByVariantIdsWithStoreAsync(query.VariantIds);

        var result = inventories
            .GroupBy(i => i.ProductVariantId)
            .Select(g => new VariantStoresResponse
            {
                VariantId = g.Key,
                Stores    = g.Select(i => new VariantStoreDto
                {
                    StoreId   = i.StoreId,
                    StoreName = i.Store.Name
                }).ToList()
            })
            .ToList();

        return ApiResponse<IReadOnlyList<VariantStoresResponse>>.Success(result);
    }
}
