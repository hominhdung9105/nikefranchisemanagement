using Inventory.Application.Common.Interfaces;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Inventory.Application.Features.Admin.Queries.GetStoresByInspector;

public record GetStoresByInspectorQuery(Guid InspectorId, PaginationRequest? Request = null)
    : IRequest<ApiResponse<PagedResult<StoreResponse>>>;

public class GetStoresByInspectorQueryHandler : IRequestHandler<GetStoresByInspectorQuery, ApiResponse<PagedResult<StoreResponse>>>
{
    private readonly IStoreRepository _storeRepo;

    public GetStoresByInspectorQueryHandler(IStoreRepository storeRepo) => _storeRepo = storeRepo;

    public async Task<ApiResponse<PagedResult<StoreResponse>>> Handle(GetStoresByInspectorQuery query, CancellationToken cancellationToken)
    {
        var pagination = query.Request ?? new PaginationRequest();
        var stores = await _storeRepo.GetByInspectorIdAsync(query.InspectorId);
        var result = stores
            .Select(s => s.ToResponse())
            .ToPagedResult(pagination.Page, pagination.PageSize);

        return ApiResponse<PagedResult<StoreResponse>>.Success(result);
    }
}
