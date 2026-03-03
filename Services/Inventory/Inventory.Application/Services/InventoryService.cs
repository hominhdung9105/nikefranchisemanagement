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
            ReservedQuantity = i.ReservedQuantity,
            AvailableQuantity = i.AvailableQuantity,
            LowStockThreshold = i.LowStockThreshold,
            UpdatedAt = i.UpdatedAt
        }).ToList();
    }

    public async Task<PagedResult<StockInventoryDto>> SearchInventoryAsync(InventorySearchRequest request)
    {
        // Validate and adjust pagination parameters
        request.Page = Math.Max(1, request.Page);
        request.PageSize = Math.Clamp(request.PageSize, 1, 100);

        // Get all inventories
        var allInventories = await _unitOfWork.StoreInventories.GetAllAsync();
        var query = allInventories.AsEnumerable();

        // Filter by store
        if (request.StoreId.HasValue)
        {
            query = query.Where(i => i.StoreId == request.StoreId.Value);
        }

        // Filter by product variant
        if (request.ProductVariantId.HasValue)
        {
            query = query.Where(i => i.ProductVariantId == request.ProductVariantId.Value);
        }

        // Filter by quantity range
        if (request.MinQuantity.HasValue)
        {
            query = query.Where(i => i.AvailableQuantity >= request.MinQuantity.Value);
        }

        if (request.MaxQuantity.HasValue)
        {
            query = query.Where(i => i.AvailableQuantity <= request.MaxQuantity.Value);
        }

        // Filter low stock items
        if (request.IsLowStock.HasValue && request.IsLowStock.Value)
        {
            query = query.Where(i => i.AvailableQuantity <= request.LowStockThreshold);
        }

        // Get total count before pagination
        var totalCount = query.Count();

        // Apply pagination
        var items = query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(i => new StockInventoryDto
            {
                Id = i.Id,
                StoreId = i.StoreId,
                ProductVariantId = i.ProductVariantId,
                Quantity = i.Quantity,
                ReservedQuantity = i.ReservedQuantity,
                AvailableQuantity = i.AvailableQuantity,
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
            ReservedQuantity = inventory.ReservedQuantity,
            AvailableQuantity = inventory.AvailableQuantity,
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
                    ReservedQuantity = 0,
                    LowStockThreshold = 10
                };
                await _unitOfWork.StoreInventories.AddAsync(inventory);
            }
            else
            {
                var oldQuantity = inventory.Quantity;
                inventory.Quantity = request.Quantity;
                inventory.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.StoreInventories.UpdateAsync(inventory);

                var transaction = new InventoryTransaction
                {
                    StoreId = storeId,
                    ProductVariantId = productVariantId,
                    TransactionType = InventoryTransactionType.Adjustment,
                    Quantity = request.Quantity - oldQuantity,
                    ReferenceType = "MANUAL",
                    CreatedBy = userId,
                    Note = request.Note ?? "Manual stock adjustment"
                };
                await _unitOfWork.InventoryTransactions.AddAsync(transaction);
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

        var isAvailable = inventory.AvailableQuantity >= request.RequiredQuantity;

        return new CheckAvailabilityResponse
        {
            Available = isAvailable,
            AvailableQuantity = inventory.AvailableQuantity,
            Message = isAvailable 
                ? $"Stock available: {inventory.AvailableQuantity} units"
                : $"Insufficient stock. Available: {inventory.AvailableQuantity}, Required: {request.RequiredQuantity}"
        };
    }

    public async Task<OperationResult> ReserveStockAsync(ReserveStockRequest request, Guid userId)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            foreach (var (productVariantId, quantity) in request.Items)
            {
                var checkResult = await CheckAvailabilityAsync(new CheckAvailabilityRequest
                {
                    StoreId = request.StoreId,
                    ProductVariantId = productVariantId,
                    RequiredQuantity = quantity
                });

                if (!checkResult.Available)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return new OperationResult
                    {
                        Success = false,
                        Message = checkResult.Message
                    };
                }
            }

            foreach (var (productVariantId, quantity) in request.Items)
            {
                var inventory = await _unitOfWork.StoreInventories
                    .GetByStoreAndProductVariantAsync(request.StoreId, productVariantId);

                if (inventory == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return new OperationResult
                    {
                        Success = false,
                        Message = $"Inventory not found for product variant {productVariantId}"
                    };
                }

                inventory.ReservedQuantity += quantity;
                inventory.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.StoreInventories.UpdateAsync(inventory);

                var transaction = new InventoryTransaction
                {
                    StoreId = request.StoreId,
                    ProductVariantId = productVariantId,
                    TransactionType = InventoryTransactionType.Reserve,
                    Quantity = quantity,
                    ReferenceType = "ORDER",
                    ReferenceId = request.OrderId,
                    CreatedBy = userId,
                    Note = $"Reserved for Order {request.OrderId}"
                };
                await _unitOfWork.InventoryTransactions.AddAsync(transaction);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return new OperationResult
            {
                Success = true,
                Message = "Stock reserved successfully"
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return new OperationResult
            {
                Success = false,
                Message = $"Failed to reserve stock: {ex.Message}"
            };
        }
    }

    public async Task<OperationResult> ReleaseStockAsync(ReleaseStockRequest request, Guid userId)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var reserveTransactions = await _unitOfWork.InventoryTransactions
                .GetTransactionsByReferenceAsync("ORDER", request.OrderId);

            var reserveItems = reserveTransactions
                .Where(t => t.TransactionType == InventoryTransactionType.Reserve && 
                           t.StoreId == request.StoreId)
                .ToList();

            if (!reserveItems.Any())
            {
                await _unitOfWork.RollbackTransactionAsync();
                return new OperationResult
                {
                    Success = false,
                    Message = "No reserved stock found for this order"
                };
            }

            foreach (var reserveTransaction in reserveItems)
            {
                var inventory = await _unitOfWork.StoreInventories
                    .GetByStoreAndProductVariantAsync(request.StoreId, reserveTransaction.ProductVariantId);

                if (inventory == null) continue;

                inventory.ReservedQuantity = Math.Max(0, inventory.ReservedQuantity - reserveTransaction.Quantity);
                inventory.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.StoreInventories.UpdateAsync(inventory);

                var releaseTransaction = new InventoryTransaction
                {
                    StoreId = request.StoreId,
                    ProductVariantId = reserveTransaction.ProductVariantId,
                    TransactionType = InventoryTransactionType.Release,
                    Quantity = reserveTransaction.Quantity,
                    ReferenceType = "ORDER",
                    ReferenceId = request.OrderId,
                    CreatedBy = userId,
                    Note = $"Released from cancelled Order {request.OrderId}"
                };
                await _unitOfWork.InventoryTransactions.AddAsync(releaseTransaction);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return new OperationResult
            {
                Success = true,
                Message = "Stock released successfully"
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return new OperationResult
            {
                Success = false,
                Message = $"Failed to release stock: {ex.Message}"
            };
        }
    }

    public async Task<OperationResult> ConfirmExportAsync(ConfirmExportRequest request, Guid userId)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var reserveTransactions = await _unitOfWork.InventoryTransactions
                .GetTransactionsByReferenceAsync("ORDER", request.OrderId);

            var reserveItems = reserveTransactions
                .Where(t => t.TransactionType == InventoryTransactionType.Reserve && 
                           t.StoreId == request.StoreId)
                .ToList();

            if (!reserveItems.Any())
            {
                await _unitOfWork.RollbackTransactionAsync();
                return new OperationResult
                {
                    Success = false,
                    Message = "No reserved stock found for this order"
                };
            }

            foreach (var reserveTransaction in reserveItems)
            {
                var inventory = await _unitOfWork.StoreInventories
                    .GetByStoreAndProductVariantAsync(request.StoreId, reserveTransaction.ProductVariantId);

                if (inventory == null) continue;

                inventory.Quantity = Math.Max(0, inventory.Quantity - reserveTransaction.Quantity);
                inventory.ReservedQuantity = Math.Max(0, inventory.ReservedQuantity - reserveTransaction.Quantity);
                inventory.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.StoreInventories.UpdateAsync(inventory);

                var exportTransaction = new InventoryTransaction
                {
                    StoreId = request.StoreId,
                    ProductVariantId = reserveTransaction.ProductVariantId,
                    TransactionType = InventoryTransactionType.Export,
                    Quantity = reserveTransaction.Quantity,
                    ReferenceType = "ORDER",
                    ReferenceId = request.OrderId,
                    CreatedBy = userId,
                    Note = $"Exported for completed Order {request.OrderId}"
                };
                await _unitOfWork.InventoryTransactions.AddAsync(exportTransaction);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return new OperationResult
            {
                Success = true,
                Message = "Stock exported successfully"
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return new OperationResult
            {
                Success = false,
                            Message = $"Failed to export stock: {ex.Message}"
                            };
                        }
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
                }
