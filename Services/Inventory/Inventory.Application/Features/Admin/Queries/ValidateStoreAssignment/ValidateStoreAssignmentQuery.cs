using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;

namespace Inventory.Application.Features.Admin.Queries.ValidateStoreAssignment;

public record ValidateStoreAssignmentQuery(Guid StoreId, Guid InspectorId)
    : IRequest<ApiResponse<StoreValidationResponse>>;

public class ValidateStoreAssignmentQueryHandler : IRequestHandler<ValidateStoreAssignmentQuery, ApiResponse<StoreValidationResponse>>
{
    private readonly IStoreRepository _storeRepo;

    public ValidateStoreAssignmentQueryHandler(IStoreRepository storeRepo) => _storeRepo = storeRepo;

    public async Task<ApiResponse<StoreValidationResponse>> Handle(ValidateStoreAssignmentQuery query, CancellationToken cancellationToken)
    {
        var isValid = await _storeRepo.ValidateStoreAssignmentAsync(query.StoreId, query.InspectorId);

        return ApiResponse<StoreValidationResponse>.Success(new StoreValidationResponse
        {
            IsValid = isValid,
            Message = isValid
                ? "Store is assigned to inspector"
                : "Store is not assigned to inspector"
        });
    }
}
