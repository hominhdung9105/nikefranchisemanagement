using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Inventory.Queries.CheckAvailability;

public record CheckAvailabilityQuery(CheckAvailabilityRequest Request)
    : IRequest<ApiResponse<CheckAvailabilityResponse>>;

public class CheckAvailabilityQueryHandler : IRequestHandler<CheckAvailabilityQuery, ApiResponse<CheckAvailabilityResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CheckAvailabilityQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<CheckAvailabilityResponse>> Handle(CheckAvailabilityQuery query, CancellationToken cancellationToken)
    {
        var req = query.Request;
        var inventory = await _unitOfWork.StoreInventories
            .GetByStoreAndProductVariantAsync(req.StoreId, req.ProductVariantId)
            ?? throw new ApiException(ResponseError.InventoryVariantNotFound);

        var isAvailable = inventory.Quantity >= req.RequiredQuantity;
        return ApiResponse<CheckAvailabilityResponse>.Success(new CheckAvailabilityResponse
        {
            Available         = isAvailable,
            AvailableQuantity = inventory.Quantity,
            Message           = isAvailable
                ? $"Stock available: {inventory.Quantity} units"
                : $"Insufficient stock. Available: {inventory.Quantity}, Required: {req.RequiredQuantity}"
        });
    }
}
