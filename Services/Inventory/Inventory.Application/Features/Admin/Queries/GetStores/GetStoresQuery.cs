using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Admin.Queries.GetStores;

public record GetStoresQuery(AdminStoreSearchRequest Request)
    : IRequest<ApiResponse<PagedResult<StoreResponse>>>;

public class GetStoresQueryHandler : IRequestHandler<GetStoresQuery, ApiResponse<PagedResult<StoreResponse>>>
{
    private readonly IStoreRepository _storeRepo;

    public GetStoresQueryHandler(IStoreRepository storeRepo) => _storeRepo = storeRepo;

    public async Task<ApiResponse<PagedResult<StoreResponse>>> Handle(GetStoresQuery query, CancellationToken cancellationToken)
    {
        var pagedStores = await _storeRepo.SearchStoresAsync(query.Request);

        var result = new PagedResult<StoreResponse>
        {
            Items      = pagedStores.Items.Select(s => s.ToResponse()).ToList(),
            TotalCount = pagedStores.TotalCount,
            Page       = pagedStores.Page,
            PageSize   = pagedStores.PageSize
        };

        return ApiResponse<PagedResult<StoreResponse>>.Success(result);
    }
}
