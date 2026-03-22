using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;

namespace Inventory.Application.Features.Inventory.Queries.GetStoreInventory;

public record GetStoreInventoryQuery(Guid StoreId)
    : IRequest<ApiResponse<IReadOnlyList<StockInventoryDto>>>;

public class GetStoreInventoryQueryHandler : IRequestHandler<GetStoreInventoryQuery, ApiResponse<IReadOnlyList<StockInventoryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStoreInventoryQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IReadOnlyList<StockInventoryDto>>> Handle(GetStoreInventoryQuery query, CancellationToken cancellationToken)
    {
        var inventories = await _unitOfWork.StoreInventories.GetInventoriesByStoreIdAsync(query.StoreId);

        var result = inventories.Select(i => new StockInventoryDto
        {
            Id                = i.Id,
            StoreId           = i.StoreId,
            ProductVariantId  = i.ProductVariantId,
            Quantity          = i.Quantity,
            LowStockThreshold = i.LowStockThreshold,
            UpdatedAt         = i.UpdatedAt
        }).ToList();

        return ApiResponse<IReadOnlyList<StockInventoryDto>>.Success(result);
    }
}
