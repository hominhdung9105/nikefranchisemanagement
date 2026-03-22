using Inventory.Application.Common.Interfaces;
using MediatR;
using Shared.Common;

namespace Inventory.Application.Features.Inventory.Queries.GetLowStockProducts;

public record GetLowStockProductsQuery(Guid StoreId)
    : IRequest<ApiResponse<IReadOnlyList<LowStockProductDto>>>;

public class GetLowStockProductsQueryHandler : IRequestHandler<GetLowStockProductsQuery, ApiResponse<IReadOnlyList<LowStockProductDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLowStockProductsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IReadOnlyList<LowStockProductDto>>> Handle(GetLowStockProductsQuery query, CancellationToken cancellationToken)
    {
        var lowStockItems = await _unitOfWork.StoreInventories.GetLowStockInventoriesAsync(query.StoreId);

        var result = lowStockItems.Select(i => new LowStockProductDto
        {
            ProductVariantId  = i.ProductVariantId,
            ProductName       = $"Variant {i.ProductVariantId}",
            SKU               = string.Empty,
            Quantity          = i.Quantity,
            LowStockThreshold = i.LowStockThreshold
        }).ToList();

        return ApiResponse<IReadOnlyList<LowStockProductDto>>.Success(result);
    }
}
