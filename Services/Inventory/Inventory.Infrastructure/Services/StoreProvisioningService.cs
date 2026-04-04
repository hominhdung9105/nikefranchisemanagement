using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Inventory.Infrastructure.Services;

public class StoreProvisioningService : IStoreProvisioningService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductCatalogClient _productCatalogClient;
    private readonly IProfileDirectoryClient _profileDirectoryClient;
    private readonly ILogger<StoreProvisioningService> _logger;

    public StoreProvisioningService(
        IUnitOfWork unitOfWork,
        IProductCatalogClient productCatalogClient,
        IProfileDirectoryClient profileDirectoryClient,
        ILogger<StoreProvisioningService> logger)
    {
        _unitOfWork = unitOfWork;
        _productCatalogClient = productCatalogClient;
        _profileDirectoryClient = profileDirectoryClient;
        _logger = logger;
    }

    public async Task EnsureNewStoreProvisionedAsync(Guid storeId, CancellationToken cancellationToken = default)
    {
        await EnsureStoreInventoriesInitializedAsync(storeId, cancellationToken);
        await EnsureInspectorAssignedAsync(storeId, cancellationToken);
    }

    public async Task EnsureStoreInventoriesInitializedAsync(Guid storeId, CancellationToken cancellationToken = default)
    {
        var variantIds = await _productCatalogClient.GetAllVariantIdsAsync(cancellationToken);
        if (variantIds.Count == 0)
        {
            _logger.LogWarning(
                "No product variants found when initializing inventory for StoreId={StoreId}.",
                storeId);
            return;
        }

        var existingInventories = await _unitOfWork.StoreInventories.GetInventoriesByStoreIdAsync(storeId);
        var existingVariantIds = existingInventories
            .Select(inventory => inventory.ProductVariantId)
            .ToHashSet();

        var newInventories = variantIds
            .Where(variantId => !existingVariantIds.Contains(variantId))
            .Select(variantId => new StoreInventory
            {
                Id = Guid.NewGuid(),
                StoreId = storeId,
                ProductVariantId = variantId,
                Quantity = 0,
                LowStockThreshold = 5,
                UpdatedAt = DateTime.UtcNow
            })
            .ToList();

        if (newInventories.Count == 0)
        {
            _logger.LogInformation(
                "Store inventory already initialized for StoreId={StoreId}.",
                storeId);
            return;
        }

        await _unitOfWork.StoreInventories.AddRangeAsync(newInventories);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Initialized {InventoryCount} zero-quantity inventory records for StoreId={StoreId}.",
            newInventories.Count,
            storeId);
    }

    private async Task EnsureInspectorAssignedAsync(Guid storeId, CancellationToken cancellationToken)
    {
        var store = await _unitOfWork.Stores.GetByIdAsync(storeId);
        if (store == null || store.AssignedInspectorId.HasValue)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(store.Region))
        {
            _logger.LogWarning("Store {StoreId} has no region. Skipping inspector auto-assignment.", storeId);
            return;
        }

        var candidates = await _profileDirectoryClient.GetActiveInspectorsByRegionAsync(
            store.Region,
            cancellationToken);
        if (candidates.Count == 0)
        {
            _logger.LogWarning(
                "No active inspector profiles found for region {Region}. StoreId={StoreId} remains unassigned.",
                store.Region,
                storeId);
            return;
        }

        var activeStoreCountMap = await _unitOfWork.Stores.CountActiveStoresByInspectorsAsync(
            candidates.Select(candidate => candidate.UserId).Distinct().ToList());

        var rankedCandidates = candidates.Select(candidate => (
                candidate.UserId,
                ActiveStores: activeStoreCountMap.GetValueOrDefault(candidate.UserId, 0),
                Capacity: candidate.MaxActiveStores))
            .ToList();

        var selected = rankedCandidates
            .Where(x => x.ActiveStores < x.Capacity)
            .OrderBy(x => x.ActiveStores)
            .ThenBy(x => x.UserId)
            .FirstOrDefault();

        if (selected == default)
        {
            _logger.LogWarning(
                "All inspectors in region {Region} are at capacity. StoreId={StoreId} remains unassigned.",
                store.Region,
                storeId);
            return;
        }

        store.AssignedInspectorId = selected.UserId;
        store.AssignedInspectorAt = DateTime.UtcNow;
        store.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Stores.UpdateAsync(store);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Auto-assigned inspector {InspectorId} to store {StoreId} in region {Region}.",
            selected.UserId,
            storeId,
            store.Region);
    }
}
