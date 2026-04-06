using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;

namespace Inventory.Application.Features.Inventory.Queries.GetFranchiseeStoreInventory;

public record GetFranchiseeStoreInventoryQuery(Guid StoreId, PaginationRequest? Request = null)
    : IRequest<ApiResponse<StoreInventoryProductsResponse>>;

public class GetFranchiseeStoreInventoryQueryHandler
    : IRequestHandler<GetFranchiseeStoreInventoryQuery, ApiResponse<StoreInventoryProductsResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductCatalogClient _productCatalogClient;
    private readonly IStoreProvisioningService _storeProvisioningService;

    public GetFranchiseeStoreInventoryQueryHandler(
        IUnitOfWork unitOfWork,
        IProductCatalogClient productCatalogClient,
        IStoreProvisioningService storeProvisioningService)
    {
        _unitOfWork = unitOfWork;
        _productCatalogClient = productCatalogClient;
        _storeProvisioningService = storeProvisioningService;
    }

    public async Task<ApiResponse<StoreInventoryProductsResponse>> Handle(
        GetFranchiseeStoreInventoryQuery query,
        CancellationToken cancellationToken)
    {
        var pagination = query.Request ?? new PaginationRequest();
        var normalizedPage = pagination.Page <= 0 ? 1 : pagination.Page;
        var normalizedPageSize = pagination.PageSize <= 0 ? 20 : pagination.PageSize;
        var store = await _unitOfWork.Stores.GetByIdAsync(query.StoreId);
        var totalInventoryCount = await _unitOfWork.StoreInventories.CountByStoreIdAsync(query.StoreId);

        if (totalInventoryCount == 0)
        {
            await _storeProvisioningService.EnsureStoreInventoriesInitializedAsync(query.StoreId, cancellationToken);
            totalInventoryCount = await _unitOfWork.StoreInventories.CountByStoreIdAsync(query.StoreId);
        }

        if (totalInventoryCount == 0)
        {
            return ApiResponse<StoreInventoryProductsResponse>.Success(new StoreInventoryProductsResponse
            {
                StoreId = query.StoreId,
                StoreName = store?.Name ?? string.Empty,
                Items = [],
                TotalCount = 0,
                Page = normalizedPage,
                PageSize = normalizedPageSize
            });
        }

        var inventories = await _unitOfWork.StoreInventories.GetInventoriesByStoreIdAsync(query.StoreId);
        var variantIds = inventories
            .Select(i => i.ProductVariantId)
            .Distinct()
            .ToList();

        var variantMetadata = await _productCatalogClient.GetVariantsByIdsAsync(variantIds, cancellationToken);
        var metadataByVariantId = variantMetadata.ToDictionary(metadata => metadata.Id);

        var groupedProducts = inventories
            .Select(inventory =>
            {
                metadataByVariantId.TryGetValue(inventory.ProductVariantId, out var metadata);
                return new
                {
                    inventory,
                    metadata
                };
            })
            .GroupBy(item => new
            {
                ProductId = item.metadata?.ProductId,
                ProductName = item.metadata?.ProductName ?? string.Empty,
                Image = item.metadata?.Images.FirstOrDefault(image => image.IsMain)?.Url
                    ?? item.metadata?.Images.FirstOrDefault()?.Url
            })
            .Select(group => new FranchiseeStoreInventoryProductDto
            {
                ProductId = group.Key.ProductId,
                ProductName = group.Key.ProductName,
                Image = group.Key.Image,
                Variants = group
                    .Select(item => new FranchiseeStoreInventoryVariantDto
                    {
                        Id = item.inventory.Id,
                        VariantId = item.inventory.ProductVariantId,
                        Color = item.metadata?.Color ?? string.Empty,
                        ColorCode = item.metadata?.ColorCode,
                        Size = item.metadata?.Size ?? string.Empty,
                        Sku = item.metadata?.Sku ?? string.Empty,
                        Price = item.metadata?.CurrentPrice ?? 0,
                        Quantity = item.inventory.Quantity,
                        LowStockThreshold = item.inventory.LowStockThreshold,
                        UpdatedAt = item.inventory.UpdatedAt
                    })
                    .OrderBy(variant => variant.Color)
                    .ThenBy(variant => variant.Size)
                    .ThenBy(variant => variant.Sku)
                    .ToList()
            })
            .OrderBy(item => item.ProductName)
            .ToList();

        var result = new StoreInventoryProductsResponse
        {
            StoreId = query.StoreId,
            StoreName = store?.Name ?? string.Empty,
            Items = groupedProducts
                .Skip((normalizedPage - 1) * normalizedPageSize)
                .Take(normalizedPageSize)
                .ToList(),
            TotalCount = groupedProducts.Count,
            Page = normalizedPage,
            PageSize = normalizedPageSize
        };

        return ApiResponse<StoreInventoryProductsResponse>.Success(result);
    }
}
