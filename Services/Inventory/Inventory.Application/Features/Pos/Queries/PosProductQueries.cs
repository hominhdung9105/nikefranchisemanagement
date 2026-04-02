using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Pos.Queries;

public record SearchPosProductsQuery(Guid StoreId, PosProductSearchRequest Request)
    : IRequest<ApiResponse<PagedResult<PosProductListItemDto>>>;

public class SearchPosProductsQueryHandler
    : IRequestHandler<SearchPosProductsQuery, ApiResponse<PagedResult<PosProductListItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductCatalogClient _productCatalogClient;
    private readonly IStoreProvisioningService _storeProvisioningService;

    public SearchPosProductsQueryHandler(
        IUnitOfWork unitOfWork,
        IProductCatalogClient productCatalogClient,
        IStoreProvisioningService storeProvisioningService)
    {
        _unitOfWork = unitOfWork;
        _productCatalogClient = productCatalogClient;
        _storeProvisioningService = storeProvisioningService;
    }

    public async Task<ApiResponse<PagedResult<PosProductListItemDto>>> Handle(
        SearchPosProductsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        var pagination = request.Request ?? new PosProductSearchRequest();
        var page = pagination.Page <= 0 ? 1 : pagination.Page;
        var pageSize = pagination.PageSize <= 0 ? 20 : Math.Min(pagination.PageSize, 100);

        var inventories = await GetStoreInventoriesAsync(request.StoreId, cancellationToken);
        var availableInventories = inventories
            .Where(inventory => inventory.Quantity > 0)
            .ToList();

        if (availableInventories.Count == 0)
        {
            return ApiResponse<PagedResult<PosProductListItemDto>>.Success(new PagedResult<PosProductListItemDto>
            {
                Items = [],
                TotalCount = 0,
                Page = page,
                PageSize = pageSize
            });
        }

        var metadataByVariantId = await GetMetadataByVariantIdAsync(
            availableInventories.Select(inventory => inventory.ProductVariantId).Distinct().ToList(),
            cancellationToken);

        var keyword = pagination.Keyword?.Trim();
        var items = availableInventories
            .Where(inventory => metadataByVariantId.ContainsKey(inventory.ProductVariantId))
            .Select(inventory =>
            {
                var metadata = metadataByVariantId[inventory.ProductVariantId];
                return new PosProductListItemDto
                {
                    VariantId = inventory.ProductVariantId,
                    ProductId = metadata.ProductId,
                    ProductName = metadata.ProductName,
                    Image = metadata.Images.FirstOrDefault(image => image.IsMain)?.Url
                        ?? metadata.Images.FirstOrDefault()?.Url,
                    Color = metadata.Color,
                    ColorCode = metadata.ColorCode,
                    Size = metadata.Size,
                    Sku = metadata.Sku,
                    Price = metadata.CurrentPrice,
                    Quantity = inventory.Quantity
                };
            });

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            items = items.Where(item =>
                item.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || item.Sku.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || item.Color.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || item.Size.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        var filteredItems = items
            .OrderBy(item => item.ProductName)
            .ThenBy(item => item.Color)
            .ThenBy(item => item.Size)
            .ToList();

        var pagedItems = filteredItems
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return ApiResponse<PagedResult<PosProductListItemDto>>.Success(new PagedResult<PosProductListItemDto>
        {
            Items = pagedItems,
            TotalCount = filteredItems.Count,
            Page = page,
            PageSize = pageSize
        });
    }

    private async Task<IReadOnlyList<global::Inventory.Domain.Entities.StoreInventory>> GetStoreInventoriesAsync(
        Guid storeId,
        CancellationToken cancellationToken)
    {
        var totalCount = await _unitOfWork.StoreInventories.CountByStoreIdAsync(storeId);
        if (totalCount == 0)
        {
            await _storeProvisioningService.EnsureStoreInventoriesInitializedAsync(storeId, cancellationToken);
        }

        return await _unitOfWork.StoreInventories.GetInventoriesByStoreIdAsync(storeId);
    }

    private async Task<Dictionary<Guid, ProductVariantInventoryMetadataDto>> GetMetadataByVariantIdAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken cancellationToken)
    {
        var metadata = await _productCatalogClient.GetVariantsByIdsAsync(variantIds, cancellationToken);
        return metadata.ToDictionary(item => item.Id);
    }
}

public record GetPosProductDetailQuery(Guid StoreId, Guid VariantId)
    : IRequest<ApiResponse<PosProductDetailDto>>;

public class GetPosProductDetailQueryHandler
    : IRequestHandler<GetPosProductDetailQuery, ApiResponse<PosProductDetailDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductCatalogClient _productCatalogClient;
    private readonly IStoreProvisioningService _storeProvisioningService;

    public GetPosProductDetailQueryHandler(
        IUnitOfWork unitOfWork,
        IProductCatalogClient productCatalogClient,
        IStoreProvisioningService storeProvisioningService)
    {
        _unitOfWork = unitOfWork;
        _productCatalogClient = productCatalogClient;
        _storeProvisioningService = storeProvisioningService;
    }

    public async Task<ApiResponse<PosProductDetailDto>> Handle(
        GetPosProductDetailQuery request,
        CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        await EnsureStoreInventoriesInitializedAsync(request.StoreId, cancellationToken);

        var inventory = await _unitOfWork.StoreInventories.GetByVariantAndStoreAsync(request.VariantId, request.StoreId);
        if (inventory == null)
            throw new ApiException(ResponseError.ProductVariantNotFound);

        var metadata = await _productCatalogClient.GetVariantsByIdsAsync([request.VariantId], cancellationToken);
        var variant = metadata.FirstOrDefault();
        if (variant == null)
            throw new ApiException(ResponseError.ProductVariantNotFoundInCatalog);

        return ApiResponse<PosProductDetailDto>.Success(new PosProductDetailDto
        {
            VariantId = inventory.ProductVariantId,
            ProductId = variant.ProductId,
            ProductName = variant.ProductName,
            Image = variant.Images.FirstOrDefault(image => image.IsMain)?.Url
                ?? variant.Images.FirstOrDefault()?.Url,
            Color = variant.Color,
            ColorCode = variant.ColorCode,
            Size = variant.Size,
            Sku = variant.Sku,
            Price = variant.CurrentPrice,
            Quantity = inventory.Quantity,
            LowStockThreshold = inventory.LowStockThreshold,
            UpdatedAt = inventory.UpdatedAt
        });
    }

    private async Task EnsureStoreInventoriesInitializedAsync(Guid storeId, CancellationToken cancellationToken)
    {
        var totalCount = await _unitOfWork.StoreInventories.CountByStoreIdAsync(storeId);
        if (totalCount == 0)
        {
            await _storeProvisioningService.EnsureStoreInventoriesInitializedAsync(storeId, cancellationToken);
        }
    }
}

