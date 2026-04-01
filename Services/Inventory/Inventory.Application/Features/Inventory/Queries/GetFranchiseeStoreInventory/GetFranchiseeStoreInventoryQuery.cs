using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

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
        var inventories = await _unitOfWork.StoreInventories.GetInventoriesByStoreIdAsync(query.StoreId);

        if (inventories.Count == 0)
        {
            await _storeProvisioningService.EnsureStoreInventoriesInitializedAsync(query.StoreId, cancellationToken);
            inventories = await _unitOfWork.StoreInventories.GetInventoriesByStoreIdAsync(query.StoreId);
        }

        if (inventories.Count == 0)
        {
            return ApiResponse<PagedResult<FranchiseeStoreInventoryItemDto>>.Success(new PagedResult<FranchiseeStoreInventoryItemDto>
            {
                Items = [],
                TotalCount = 0,
                Page = pagination.Page <= 0 ? 1 : pagination.Page,
                PageSize = pagination.PageSize <= 0 ? 20 : pagination.PageSize
            });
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

        IEnumerable<FranchiseeStoreInventoryItemDto> projected = inventories.Select(inventory =>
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
        });

        var result = projected
            .OrderByDescending(i => i.UpdatedAt ?? DateTime.MinValue)
            .ToPagedResult(pagination.Page, pagination.PageSize);

        return ApiResponse<PagedResult<FranchiseeStoreInventoryItemDto>>.Success(result);
    }
}
