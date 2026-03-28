using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Inventory.Queries.GetInventoryByVariant;

public record GetInventoryByVariantQuery(Guid StoreId, Guid ProductVariantId)
    : IRequest<ApiResponse<StockInventoryDto>>;

public class GetInventoryByVariantQueryHandler : IRequestHandler<GetInventoryByVariantQuery, ApiResponse<StockInventoryDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetInventoryByVariantQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<StockInventoryDto>> Handle(GetInventoryByVariantQuery query, CancellationToken cancellationToken)
    {
        var inventory = await _unitOfWork.StoreInventories
            .GetByStoreAndProductVariantAsync(query.StoreId, query.ProductVariantId)
            ?? throw new ApiException(ResponseError.InventoryVariantNotFound);

        return ApiResponse<StockInventoryDto>.Success(new StockInventoryDto
        {
            Id                = inventory.Id,
            StoreId           = inventory.StoreId,
            ProductVariantId  = inventory.ProductVariantId,
            Quantity          = inventory.Quantity,
            LowStockThreshold = inventory.LowStockThreshold,
            UpdatedAt         = inventory.UpdatedAt
        });
    }
}
