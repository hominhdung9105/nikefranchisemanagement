using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Pos.Queries;

public record SearchPosProductsQuery(Guid StoreId, PosProductSearchRequest Request)
    : IRequest<ApiResponse<PagedResult<PosProductGroupDto>>>;

public class SearchPosProductsQueryHandler
    : IRequestHandler<SearchPosProductsQuery, ApiResponse<PagedResult<PosProductGroupDto>>>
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

    public async Task<ApiResponse<PagedResult<PosProductGroupDto>>> Handle(
        SearchPosProductsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        var pagination = request.Request ?? new PosProductSearchRequest();
        var page = pagination.Page <= 0 ? 1 : pagination.Page;
        var pageSize = pagination.PageSize <= 0 ? 20 : Math.Min(pagination.PageSize, 100);

        var inventories = await GetStoreInventoriesAsync(request.StoreId, cancellationToken);
        if (inventories.Count == 0)
        {
            return ApiResponse<PagedResult<PosProductGroupDto>>.Success(new PagedResult<PosProductGroupDto>
            {
                Items = [],
                TotalCount = 0,
                Page = page,
                PageSize = pageSize
            });
        }

        var metadataByVariantId = await GetMetadataByVariantIdAsync(
            inventories.Select(inventory => inventory.ProductVariantId).Distinct().ToList(),
            cancellationToken);

        var keyword = pagination.Keyword?.Trim();
        var items = inventories
            .Where(inventory => metadataByVariantId.ContainsKey(inventory.ProductVariantId))
            .Select(inventory =>
            {
                var metadata = metadataByVariantId[inventory.ProductVariantId];
                return new
                {
                    ProductId = metadata.ProductId,
                    ProductName = metadata.ProductName,
                    Image = metadata.Images.FirstOrDefault(image => image.IsMain)?.Url
                        ?? metadata.Images.FirstOrDefault()?.Url,
                    Variant = new PosProductVariantListItemDto
                    {
                        VariantId = inventory.ProductVariantId,
                        Color = metadata.Color,
                        ColorCode = metadata.ColorCode,
                        Size = metadata.Size,
                        Sku = metadata.Sku,
                        Price = metadata.CurrentPrice,
                        Quantity = inventory.Quantity
                    }
                };
            });

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            items = items.Where(item =>
                item.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || item.Variant.Sku.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || item.Variant.Color.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || item.Variant.Size.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        var filteredItems = items
            .GroupBy(item => new { item.ProductId, item.ProductName, item.Image })
            .Select(group => new PosProductGroupDto
            {
                ProductId = group.Key.ProductId,
                ProductName = group.Key.ProductName,
                Image = group.Key.Image,
                Variants = group
                    .Select(item => item.Variant)
                    .OrderBy(variant => variant.Color)
                    .ThenBy(variant => variant.Size)
                    .ThenBy(variant => variant.Sku)
                    .ToList()
            })
            .OrderBy(item => item.ProductName)
            .ToList();

        var pagedItems = filteredItems
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return ApiResponse<PagedResult<PosProductGroupDto>>.Success(new PagedResult<PosProductGroupDto>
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
