using Inventory.Application.Common.Interfaces;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Inventory.Application.Features.Inventory.Queries.GetLowStockProducts;

public record GetLowStockProductsQuery(Guid StoreId, PaginationRequest? Request = null)
    : IRequest<ApiResponse<PagedResult<LowStockProductDto>>>;

public class GetLowStockProductsQueryHandler : IRequestHandler<GetLowStockProductsQuery, ApiResponse<PagedResult<LowStockProductDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLowStockProductsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<PagedResult<LowStockProductDto>>> Handle(GetLowStockProductsQuery query, CancellationToken cancellationToken)
    {
        var pagination = query.Request ?? new PaginationRequest();
        var lowStockItems = await _unitOfWork.StoreInventories.GetLowStockInventoriesAsync(query.StoreId);

        var result = lowStockItems.Select(i => new LowStockProductDto
        {
            ProductVariantId  = i.ProductVariantId,
            ProductName       = $"Variant {i.ProductVariantId}",
            SKU               = string.Empty,
            Quantity          = i.Quantity,
            LowStockThreshold = i.LowStockThreshold
        })
        .OrderBy(i => i.Quantity)
        .ToPagedResult(pagination.Page, pagination.PageSize);

        return ApiResponse<PagedResult<LowStockProductDto>>.Success(result);
    }
}
