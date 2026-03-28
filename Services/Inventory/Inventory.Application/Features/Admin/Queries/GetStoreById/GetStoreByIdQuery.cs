using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Admin.Queries.GetStoreById;

public record GetStoreByIdQuery(Guid StoreId)
    : IRequest<ApiResponse<StoreResponse>>;

public class GetStoreByIdQueryHandler : IRequestHandler<GetStoreByIdQuery, ApiResponse<StoreResponse>>
{
    private readonly IStoreRepository _storeRepo;

    public GetStoreByIdQueryHandler(IStoreRepository storeRepo) => _storeRepo = storeRepo;

    public async Task<ApiResponse<StoreResponse>> Handle(GetStoreByIdQuery query, CancellationToken cancellationToken)
    {
        var store = await _storeRepo.GetByIdAsync(query.StoreId)
            ?? throw new ApiException(ResponseError.StoreNotFound);

        return ApiResponse<StoreResponse>.Success(store.ToResponse());
    }
}
