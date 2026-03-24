using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common;

namespace Inventory.Application.Features.Inventory.Queries.GetFranchiseeStoreInventory;

public record GetFranchiseeStoreInventoryQuery(Guid StoreId)
    : IRequest<ApiResponse<IReadOnlyList<FranchiseeStoreInventoryItemDto>>>;

public class GetFranchiseeStoreInventoryQueryHandler
    : IRequestHandler<GetFranchiseeStoreInventoryQuery, ApiResponse<IReadOnlyList<FranchiseeStoreInventoryItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductCatalogClient _productCatalogClient;

    public GetFranchiseeStoreInventoryQueryHandler(
        IUnitOfWork unitOfWork,
        IProductCatalogClient productCatalogClient)
    {
        _unitOfWork = unitOfWork;
        _productCatalogClient = productCatalogClient;
    }

    public async Task<ApiResponse<IReadOnlyList<FranchiseeStoreInventoryItemDto>>> Handle(
        GetFranchiseeStoreInventoryQuery query,
        CancellationToken cancellationToken)
    {
        var inventories = await _unitOfWork.StoreInventories.GetInventoriesByStoreIdAsync(query.StoreId);

        if (inventories.Count == 0)
        {
            return ApiResponse<IReadOnlyList<FranchiseeStoreInventoryItemDto>>.Success([]);
        }

        var variantIds = inventories
            .Select(i => i.ProductVariantId)
            .Distinct()
            .ToList();

        var variantTasks = variantIds.ToDictionary(
            variantId => variantId,
            variantId => _productCatalogClient.GetVariantByIdAsync(variantId, cancellationToken));

        await Task.WhenAll(variantTasks.Values);

        var variants = variantTasks.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.Result);

        var productIds = variants.Values
            .Where(variant => variant is not null)
            .Select(variant => variant!.ProductId)
            .Distinct()
            .ToList();

        var productTasks = productIds.ToDictionary(
            productId => productId,
            productId => _productCatalogClient.GetProductByIdAsync(productId, cancellationToken));

        await Task.WhenAll(productTasks.Values);

        var products = productTasks.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.Result);

        var result = inventories.Select(inventory =>
        {
            variants.TryGetValue(inventory.ProductVariantId, out var variant);

            ProductDetailsDto? product = null;
            if (variant is not null)
            {
                products.TryGetValue(variant.ProductId, out product);
            }

            return new FranchiseeStoreInventoryItemDto
            {
                Id = inventory.Id,
                StoreId = inventory.StoreId,
                ProductId = variant?.ProductId,
                ProductName = product?.Name ?? variant?.ProductName ?? string.Empty,
                Image = product?.Images.FirstOrDefault(image => image.IsMain)?.Url
                    ?? product?.Images.FirstOrDefault()?.Url,
                VariantId = inventory.ProductVariantId,
                Color = variant?.Color ?? string.Empty,
                ColorCode = variant?.ColorCode,
                Size = variant?.Size ?? string.Empty,
                Sku = variant?.Sku ?? string.Empty,
                Price = variant?.CurrentPrice ?? 0,
                Quantity = inventory.Quantity,
                LowStockThreshold = inventory.LowStockThreshold,
                UpdatedAt = inventory.UpdatedAt
            };
        }).ToList();

        return ApiResponse<IReadOnlyList<FranchiseeStoreInventoryItemDto>>.Success(result);
    }
}
