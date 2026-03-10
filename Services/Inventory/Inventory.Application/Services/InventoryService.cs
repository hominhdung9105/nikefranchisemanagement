using Inventory.Application.DTOs;
using Inventory.Application.Interface.Repositories;
using Inventory.Application.Interface.Services;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Shared.Common.Dtos;

namespace Inventory.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public InventoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<StockInventoryDto>> GetStoreInventoryAsync(Guid storeId)
    {
        var inventories = await _unitOfWork.StoreInventories.GetInventoriesByStoreIdAsync(storeId);

        return inventories.Select(i => new StockInventoryDto
        {
            Id = i.Id,
            StoreId = i.StoreId,
            ProductVariantId = i.ProductVariantId,
            Quantity = i.Quantity,
            LowStockThreshold = i.LowStockThreshold,
            UpdatedAt = i.UpdatedAt
        }).ToList();
    }

    public async Task<PagedResult<StockInventoryDto>> SearchInventoryAsync(InventorySearchRequest request)
    {
        request.Page = Math.Max(1, request.Page);
        request.PageSize = Math.Clamp(request.PageSize, 1, 100);

        var allInventories = await _unitOfWork.StoreInventories.GetAllAsync();
        var query = allInventories.AsEnumerable();

        if (request.StoreId.HasValue)
        {
            query = query.Where(i => i.StoreId == request.StoreId.Value);
        }

        if (request.ProductVariantId.HasValue)
        {
            query = query.Where(i => i.ProductVariantId == request.ProductVariantId.Value);
        }

        if (request.MinQuantity.HasValue)
        {
            query = query.Where(i => i.Quantity >= request.MinQuantity.Value);
        }

        if (request.MaxQuantity.HasValue)
        {
            query = query.Where(i => i.Quantity <= request.MaxQuantity.Value);
        }

        if (request.IsLowStock.HasValue && request.IsLowStock.Value)
        {
            query = query.Where(i => i.Quantity <= i.LowStockThreshold);
        }

        var totalCount = query.Count();

        var items = query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(i => new StockInventoryDto
            {
                Id = i.Id,
                StoreId = i.StoreId,
                ProductVariantId = i.ProductVariantId,
                Quantity = i.Quantity,
                LowStockThreshold = i.LowStockThreshold,
                UpdatedAt = i.UpdatedAt
            })
            .ToList();

        return new PagedResult<StockInventoryDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    public async Task<StockInventoryDto?> GetInventoryByVariantAsync(Guid storeId, Guid productVariantId)
    {
        var inventory = await _unitOfWork.StoreInventories
            .GetByStoreAndProductVariantAsync(storeId, productVariantId);

        if (inventory == null)
            return null;

        return new StockInventoryDto
        {
            Id = inventory.Id,
            StoreId = inventory.StoreId,
            ProductVariantId = inventory.ProductVariantId,
            Quantity = inventory.Quantity,
            LowStockThreshold = inventory.LowStockThreshold,
            UpdatedAt = inventory.UpdatedAt
        };
    }

    public async Task<OperationResult> UpdateInventoryAsync(
        Guid storeId, 
        Guid productVariantId, 
        UpdateStockRequest request, 
        Guid userId)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var inventory = await _unitOfWork.StoreInventories
                .GetByStoreAndProductVariantAsync(storeId, productVariantId);

            if (inventory == null)
            {
                inventory = new StoreInventory
                {
                    StoreId = storeId,
                    ProductVariantId = productVariantId,
                    Quantity = request.Quantity,
                    LowStockThreshold = 10
                };
                await _unitOfWork.StoreInventories.AddAsync(inventory);

                // Record IN transaction for new inventory
                var inTransaction = new InventoryTransaction
                {
                    StoreId = storeId,
                    ProductVariantId = productVariantId,
                    TransactionType = InventoryTransactionType.IN,
                    Quantity = request.Quantity,
                    ReferenceType = "MANUAL",
                    CreatedBy = userId,
                    Note = request.Note ?? "Initial stock setup"
                };
                await _unitOfWork.InventoryTransactions.AddAsync(inTransaction);
            }
            else
            {
                var oldQuantity = inventory.Quantity;
                var diff = request.Quantity - oldQuantity;
                inventory.Quantity = request.Quantity;
                inventory.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.StoreInventories.UpdateAsync(inventory);

                if (diff != 0)
                {
                    var transaction = new InventoryTransaction
                    {
                        StoreId = storeId,
                        ProductVariantId = productVariantId,
                        TransactionType = diff > 0 ? InventoryTransactionType.IN : InventoryTransactionType.OUT,
                        Quantity = Math.Abs(diff),
                        ReferenceType = "MANUAL",
                        CreatedBy = userId,
                        Note = request.Note ?? "Manual stock adjustment"
                    };
                    await _unitOfWork.InventoryTransactions.AddAsync(transaction);
                }
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return new OperationResult
            {
                Success = true,
                Message = "Stock updated successfully"
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return new OperationResult
            {
                Success = false,
                Message = $"Failed to update stock: {ex.Message}"
            };
        }
    }

    public async Task<OperationResult> DeductStockAsync(Guid storeId, DeductStockRequest request, Guid userId)
    {
        if (request.Items == null || request.Items.Count == 0)
            return Fail("Items cannot be empty", "INVALID_REQUEST");

        if (request.Items.Any(i => i.Quantity <= 0))
            return Fail("All item quantities must be greater than 0", "INVALID_REQUEST");

        var store = await _unitOfWork.Stores.GetByIdAsync(storeId);
        if (store == null)
            return Fail("Store not found", "NOT_FOUND");

        try
        {
            await _unitOfWork.BeginTransactionAsync();

            foreach (var item in request.Items)
            {
                var inventory = await _unitOfWork.StoreInventories
                    .GetByStoreAndProductVariantAsync(storeId, item.ProductVariantId);

                if (inventory == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Fail(
                        $"Product variant {item.ProductVariantId} not found in store {storeId}",
                        "INSUFFICIENT_STOCK");
                }

                if (item.RowVersion is { Length: > 0 } && !inventory.RowVersion.SequenceEqual(item.RowVersion))
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Fail(
                        $"Stock version conflict for variant {item.ProductVariantId}. Please refresh and retry.",
                        "VERSION_CONFLICT");
                }

                if (inventory.Quantity < item.Quantity)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Fail(
                        $"Insufficient stock for variant {item.ProductVariantId}. Available: {inventory.Quantity}, Requested: {item.Quantity}.",
                        "INSUFFICIENT_STOCK");
                }

                inventory.Quantity -= item.Quantity;
                inventory.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.StoreInventories.UpdateAsync(inventory);

                await _unitOfWork.InventoryTransactions.AddAsync(new InventoryTransaction
                {
                    StoreId = storeId,
                    ProductVariantId = item.ProductVariantId,
                    TransactionType = InventoryTransactionType.OUT,
                    Quantity = item.Quantity,
                    ReferenceType = "ORDER",
                    CreatedBy = userId,
                    Note = "Stock deducted by POS order"
                });
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return new OperationResult
            {
                Success = true,
                Message = "Stock deducted successfully"
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();

            if (string.Equals(ex.GetType().Name, "DbUpdateConcurrencyException", StringComparison.Ordinal))
            {
                return Fail("Stock version conflict detected. Please retry.", "VERSION_CONFLICT");
            }

            return Fail($"Failed to deduct stock: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<OperationResult> AddStockAsync(Guid storeId, AddStockRequest request, Guid userId)
    {
        if (request.Items == null || request.Items.Count == 0)
            return Fail("Items cannot be empty", "INVALID_REQUEST");

        if (request.Items.Any(i => i.Quantity <= 0))
            return Fail("All item quantities must be greater than 0", "INVALID_REQUEST");

        var store = await _unitOfWork.Stores.GetByIdAsync(storeId);
        if (store == null)
            return Fail("Store not found", "NOT_FOUND");

        var referenceType = string.IsNullOrWhiteSpace(request.ReferenceType)
            ? "PURCHASE_ORDER"
            : request.ReferenceType.Trim();

        try
        {
            await _unitOfWork.BeginTransactionAsync();

            foreach (var item in request.Items)
            {
                var inventory = await _unitOfWork.StoreInventories
                    .GetByStoreAndProductVariantAsync(storeId, item.ProductVariantId);

                if (inventory == null)
                {
                    inventory = new StoreInventory
                    {
                        StoreId = storeId,
                        ProductVariantId = item.ProductVariantId,
                        Quantity = item.Quantity,
                        LowStockThreshold = 5,
                        UpdatedAt = DateTime.UtcNow
                    };

                    await _unitOfWork.StoreInventories.AddAsync(inventory);
                }
                else
                {
                    inventory.Quantity += item.Quantity;
                    inventory.UpdatedAt = DateTime.UtcNow;
                    await _unitOfWork.StoreInventories.UpdateAsync(inventory);
                }

                await _unitOfWork.InventoryTransactions.AddAsync(new InventoryTransaction
                {
                    StoreId = storeId,
                    ProductVariantId = item.ProductVariantId,
                    TransactionType = InventoryTransactionType.IN,
                    Quantity = item.Quantity,
                    ReferenceType = referenceType,
                    ReferenceId = request.ReferenceId,
                    CreatedBy = userId,
                    Note = "Stock added from inbound flow"
                });
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return new OperationResult
            {
                Success = true,
                Message = "Stock added successfully"
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return Fail($"Failed to add stock: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<IReadOnlyList<LowStockProductDto>> GetLowStockProductsAsync(Guid storeId)
    {
        var lowStockItems = await _unitOfWork.StoreInventories.GetLowStockInventoriesAsync(storeId);

        return lowStockItems
            .Select(i => new LowStockProductDto
            {
                ProductVariantId = i.ProductVariantId,
                ProductName = $"Variant {i.ProductVariantId}",
                SKU = string.Empty,
                Quantity = i.Quantity,
                LowStockThreshold = i.LowStockThreshold
            })
            .ToList();
    }

    public async Task<CheckAvailabilityResponse> CheckAvailabilityAsync(CheckAvailabilityRequest request)
    {
        var inventory = await _unitOfWork.StoreInventories
            .GetByStoreAndProductVariantAsync(request.StoreId, request.ProductVariantId);

        if (inventory == null)
        {
            return new CheckAvailabilityResponse
            {
                Available = false,
                AvailableQuantity = 0,
                Message = "Product variant not found in this store"
            };
        }

        var isAvailable = inventory.Quantity >= request.RequiredQuantity;

        return new CheckAvailabilityResponse
        {
            Available = isAvailable,
            AvailableQuantity = inventory.Quantity,
            Message = isAvailable 
                ? $"Stock available: {inventory.Quantity} units"
                : $"Insufficient stock. Available: {inventory.Quantity}, Required: {request.RequiredQuantity}"
        };
    }

    public async Task<IReadOnlyList<VariantStoresResponse>> GetStoresByVariantIdsAsync(IEnumerable<Guid> variantIds)
    {
        var inventories = await _unitOfWork.StoreInventories.GetByVariantIdsWithStoreAsync(variantIds);

        return inventories
            .GroupBy(i => i.ProductVariantId)
            .Select(g => new VariantStoresResponse
            {
                VariantId = g.Key,
                Stores = g.Select(i => new VariantStoreDto
                {
                    StoreId = i.StoreId,
                    StoreName = i.Store.Name
                }).ToList()
            })
            .ToList();
    }

    private static OperationResult Fail(string message, string errorCode)
    {
        return new OperationResult
        {
            Success = false,
            Message = message,
            Data = new Dictionary<string, object>
            {
                ["errorCode"] = errorCode
            }
        };
    }
}
