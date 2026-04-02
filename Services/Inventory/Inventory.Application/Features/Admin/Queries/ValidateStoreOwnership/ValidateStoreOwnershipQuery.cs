using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;

namespace Inventory.Application.Features.Admin.Queries.ValidateStoreOwnership;

public record ValidateStoreOwnershipQuery(Guid StoreId, Guid FranchiseeId)
    : IRequest<ApiResponse<StoreValidationResponse>>;

public class ValidateStoreOwnershipQueryHandler : IRequestHandler<ValidateStoreOwnershipQuery, ApiResponse<StoreValidationResponse>>
{
    private readonly IStoreRepository _storeRepo;

    public ValidateStoreOwnershipQueryHandler(IStoreRepository storeRepo) => _storeRepo = storeRepo;

    public async Task<ApiResponse<StoreValidationResponse>> Handle(ValidateStoreOwnershipQuery query, CancellationToken cancellationToken)
    {
        var isValid = await _storeRepo.ValidateStoreOwnershipAsync(query.StoreId, query.FranchiseeId);

        return ApiResponse<StoreValidationResponse>.Success(new StoreValidationResponse
        {
            IsValid = isValid,
            Message = isValid
                ? "Store belongs to franchisee"
                : "Store does not belong to franchisee"
        });
    }
}
