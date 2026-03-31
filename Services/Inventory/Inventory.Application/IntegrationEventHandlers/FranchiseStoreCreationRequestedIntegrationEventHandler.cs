using Inventory.Application.Features.Admin.Commands.CreateStore;
using Inventory.Application.Features.Common.Dtos;
using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;
using Shared.IntegrationEvents.Events.Inventory;

namespace Inventory.Application.IntegrationEventHandlers;

public class FranchiseStoreCreationRequestedIntegrationEventHandler
    : IIntegrationEventHandler<FranchiseStoreCreationRequestedIntegrationEvent>
{
    private readonly IMediator _mediator;
    private readonly IEventBus _eventBus;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductCatalogClient _productCatalogClient;
    private readonly ILogger<FranchiseStoreCreationRequestedIntegrationEventHandler> _logger;

    // Dùng Guid.Empty làm system actor khi store được tạo tự động qua event
    private static readonly Guid SystemActorId = Guid.Empty;

    public FranchiseStoreCreationRequestedIntegrationEventHandler(
        IMediator mediator,
        IEventBus eventBus,
        IUnitOfWork unitOfWork,
        IProductCatalogClient productCatalogClient,
        ILogger<FranchiseStoreCreationRequestedIntegrationEventHandler> logger)
    {
        _mediator = mediator;
        _eventBus = eventBus;
        _unitOfWork = unitOfWork;
        _productCatalogClient = productCatalogClient;
        _logger   = logger;
    }

    public async Task Handle(FranchiseStoreCreationRequestedIntegrationEvent @event)
    {
        _logger.LogInformation(
            "Handling FranchiseStoreCreationRequestedIntegrationEvent: ContractId={ContractId}, FranchiseeId={FranchiseeId}",
            @event.ContractId, @event.FranchiseeId);

        try
        {
            var request = new CreateStoreRequest
            {
                FranchiseeId = @event.FranchiseeId,
                ContractId   = @event.ContractId,
                Name         = $"Nike Store - {@event.FranchiseeName}",
                Region       = @event.Region,
                AddressLine  = @event.AddressLine,
                City         = @event.City,
                Area         = @event.Area,
                Phone        = @event.Phone,
                Email        = @event.Email
            };

            var result = await _mediator.Send(new CreateStoreCommand(SystemActorId, request));

            if (result.Succeeded && result.Data != null)
            {
                await InitializeStoreInventoriesAsync(result.Data.Id);
                await AssignInspectorAsync(result.Data.Id);

                _logger.LogInformation(
                    "Store created successfully. StoreId={StoreId} for ContractId={ContractId}",
                    result.Data.Id, @event.ContractId);

                await _eventBus.PublishAsync(new StoreCreatedIntegrationEvent
                {
                    StoreId      = result.Data.Id,
                    FranchiseeId = @event.FranchiseeId,
                    ContractId   = @event.ContractId
                });
            }
            else
            {
                _logger.LogWarning(
                    "Store creation returned failure for ContractId={ContractId}: {Message}",
                    @event.ContractId, result.Message);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error handling FranchiseStoreCreationRequestedIntegrationEvent for ContractId={ContractId}",
                @event.ContractId);
        }
    }

    private async Task AssignInspectorAsync(Guid storeId)
    {
        var store = await _unitOfWork.Stores.GetByIdAsync(storeId);
        if (store == null)
        {
            return;
        }

        if (store.AssignedInspectorId.HasValue)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(store.Region))
        {
            _logger.LogWarning("Store {StoreId} has no region. Skipping inspector auto-assignment.", storeId);
            return;
        }

        var candidates = await _unitOfWork.InspectorProfiles.GetActiveByRegionAsync(store.Region);
        if (candidates.Count == 0)
        {
            _logger.LogWarning(
                "No active inspector profiles found for region {Region}. StoreId={StoreId} remains unassigned.",
                store.Region,
                storeId);
            return;
        }

        var rankedCandidates = new List<(Guid UserId, int ActiveStores, int Capacity)>();
        foreach (var candidate in candidates)
        {
            var activeStores = await _unitOfWork.Stores.CountActiveStoresByInspectorAsync(candidate.UserId);
            rankedCandidates.Add((candidate.UserId, activeStores, candidate.MaxActiveStores));
        }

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

    private async Task InitializeStoreInventoriesAsync(Guid storeId)
    {
        var variantIds = await _productCatalogClient.GetAllActiveVariantIdsAsync();
        if (variantIds.Count == 0)
        {
            _logger.LogWarning(
                "No active product variants found when initializing inventory for StoreId={StoreId}",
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
                "Store inventory already initialized for StoreId={StoreId}",
                storeId);
            return;
        }

        foreach (var inventory in newInventories)
        {
            await _unitOfWork.StoreInventories.AddAsync(inventory);
        }

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Initialized {InventoryCount} zero-quantity inventory records for StoreId={StoreId}",
            newInventories.Count, storeId);
    }
}
