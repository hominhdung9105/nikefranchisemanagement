using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;

namespace Inventory.Application.Features.Inventory.Queries.SearchInventory;

public record SearchInventoryQuery(InventorySearchRequest Request)
    : IRequest<ApiResponse<PagedResult<StockInventoryDto>>>;

public class SearchInventoryQueryHandler : IRequestHandler<SearchInventoryQuery, ApiResponse<PagedResult<StockInventoryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchInventoryQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<PagedResult<StockInventoryDto>>> Handle(SearchInventoryQuery query, CancellationToken cancellationToken)
    {
        var req = query.Request;
        req.Page     = Math.Max(1, req.Page);
        req.PageSize = Math.Clamp(req.PageSize, 1, 100);

        var allInventories = await _unitOfWork.StoreInventories.GetAllAsync();
        var q = allInventories.AsEnumerable();

        if (req.StoreId.HasValue)
            q = q.Where(i => i.StoreId == req.StoreId.Value);
        if (req.ProductVariantId.HasValue)
            q = q.Where(i => i.ProductVariantId == req.ProductVariantId.Value);
        if (req.MinQuantity.HasValue)
            q = q.Where(i => i.Quantity >= req.MinQuantity.Value);
        if (req.MaxQuantity.HasValue)
            q = q.Where(i => i.Quantity <= req.MaxQuantity.Value);
        if (req.IsLowStock.HasValue && req.IsLowStock.Value)
            q = q.Where(i => i.Quantity <= i.LowStockThreshold);

        var totalCount = q.Count();
        var items = q
            .Skip((req.Page - 1) * req.PageSize)
            .Take(req.PageSize)
            .Select(i => new StockInventoryDto
            {
                Id                = i.Id,
                StoreId           = i.StoreId,
                ProductVariantId  = i.ProductVariantId,
                Quantity          = i.Quantity,
                LowStockThreshold = i.LowStockThreshold,
                UpdatedAt         = i.UpdatedAt
            })
            .ToList();

        return ApiResponse<PagedResult<StockInventoryDto>>.Success(new PagedResult<StockInventoryDto>
        {
            Items      = items,
            TotalCount = totalCount,
            Page       = req.Page,
            PageSize   = req.PageSize
        });
    }
}
