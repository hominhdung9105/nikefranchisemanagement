using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;

namespace Inventory.Application.Features.Inventory.Queries.GetFranchiseeStoreInventory;

public record GetFranchiseeStoreInventoryQuery(Guid StoreId, PaginationRequest? Request = null)
    : IRequest<ApiResponse<PagedResult<FranchiseeStoreInventoryItemDto>>>;

public class GetFranchiseeStoreInventoryQueryHandler
    : IRequestHandler<GetFranchiseeStoreInventoryQuery, ApiResponse<PagedResult<FranchiseeStoreInventoryItemDto>>>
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

    public async Task<ApiResponse<PagedResult<FranchiseeStoreInventoryItemDto>>> Handle(
        GetFranchiseeStoreInventoryQuery query,
        CancellationToken cancellationToken)
    {
        var pagination = query.Request ?? new PaginationRequest();
        var normalizedPage = pagination.Page <= 0 ? 1 : pagination.Page;
        var normalizedPageSize = pagination.PageSize <= 0 ? 20 : pagination.PageSize;
        var totalCount = await _unitOfWork.StoreInventories.CountByStoreIdAsync(query.StoreId);

        if (totalCount == 0)
        {
            await _storeProvisioningService.EnsureStoreInventoriesInitializedAsync(query.StoreId, cancellationToken);
            totalCount = await _unitOfWork.StoreInventories.CountByStoreIdAsync(query.StoreId);
        }

        if (totalCount == 0)
        {
            return ApiResponse<PagedResult<FranchiseeStoreInventoryItemDto>>.Success(new PagedResult<FranchiseeStoreInventoryItemDto>
            {
                Items = [],
                TotalCount = 0,
                Page = normalizedPage,
                PageSize = normalizedPageSize
            });
        }

        var inventories = await _unitOfWork.StoreInventories.GetInventoriesByStoreIdPagedAsync(
            query.StoreId,
            normalizedPage,
            normalizedPageSize);

        var variantIds = inventories
            .Select(i => i.ProductVariantId)
            .Distinct()
            .ToList();

        var variantMetadata = await _productCatalogClient.GetVariantsByIdsAsync(variantIds, cancellationToken);
        var metadataByVariantId = variantMetadata.ToDictionary(metadata => metadata.Id);

        IEnumerable<FranchiseeStoreInventoryItemDto> projected = inventories.Select(inventory =>
        {
            metadataByVariantId.TryGetValue(inventory.ProductVariantId, out var metadata);

            return new FranchiseeStoreInventoryItemDto
            {
                Id = inventory.Id,
                StoreId = inventory.StoreId,
                ProductId = metadata?.ProductId,
                ProductName = metadata?.ProductName ?? string.Empty,
                Image = metadata?.Images.FirstOrDefault(image => image.IsMain)?.Url
                    ?? metadata?.Images.FirstOrDefault()?.Url,
                VariantId = inventory.ProductVariantId,
                Color = metadata?.Color ?? string.Empty,
                ColorCode = metadata?.ColorCode,
                Size = metadata?.Size ?? string.Empty,
                Sku = metadata?.Sku ?? string.Empty,
                Price = metadata?.CurrentPrice ?? 0,
                Quantity = inventory.Quantity,
                LowStockThreshold = inventory.LowStockThreshold,
                UpdatedAt = inventory.UpdatedAt
            };
        });

        var result = new PagedResult<FranchiseeStoreInventoryItemDto>
        {
            Items = projected.ToList(),
            TotalCount = totalCount,
            Page = normalizedPage,
            PageSize = normalizedPageSize
        };

        return ApiResponse<PagedResult<FranchiseeStoreInventoryItemDto>>.Success(result);
    }
}
