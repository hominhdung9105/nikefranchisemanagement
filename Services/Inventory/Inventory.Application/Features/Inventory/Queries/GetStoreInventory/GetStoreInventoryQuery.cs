using Inventory.Application.Common.Interfaces;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Inventory.Application.Features.Inventory.Queries.GetStoreInventory;

public record GetStoreInventoryQuery(Guid StoreId, PaginationRequest? Request = null)
    : IRequest<ApiResponse<PagedResult<StockInventoryDto>>>;

public class GetStoreInventoryQueryHandler : IRequestHandler<GetStoreInventoryQuery, ApiResponse<PagedResult<StockInventoryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStoreInventoryQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<PagedResult<StockInventoryDto>>> Handle(GetStoreInventoryQuery query, CancellationToken cancellationToken)
    {
        var pagination = query.Request ?? new PaginationRequest();
        var inventories = await _unitOfWork.StoreInventories.GetInventoriesByStoreIdAsync(query.StoreId);

        var result = inventories.Select(i => new StockInventoryDto
        {
            Id                = i.Id,
            StoreId           = i.StoreId,
            ProductVariantId  = i.ProductVariantId,
            Quantity          = i.Quantity,
            LowStockThreshold = i.LowStockThreshold,
            UpdatedAt         = i.UpdatedAt
        })
        .OrderByDescending(i => i.UpdatedAt ?? DateTime.MinValue)
        .ToPagedResult(pagination.Page, pagination.PageSize);

        return ApiResponse<PagedResult<StockInventoryDto>>.Success(result);
    }
}
