using Inventory.Application.DTOs;
using Shared.Common.Dtos;

namespace Inventory.Application.Interface.Services;

public interface IInventoryService
{
    Task<IReadOnlyList<StockInventoryDto>> GetStoreInventoryAsync(Guid storeId);
    Task<PagedResult<StockInventoryDto>> SearchInventoryAsync(InventorySearchRequest request);
    Task<StockInventoryDto?> GetInventoryByVariantAsync(Guid storeId, Guid productVariantId);
    Task<OperationResult> UpdateInventoryAsync(Guid storeId, Guid productVariantId, UpdateStockRequest request, Guid userId);
    Task<OperationResult> DeductStockAsync(Guid storeId, DeductStockRequest request, Guid userId);
    Task<OperationResult> AddStockAsync(Guid storeId, AddStockRequest request, Guid userId);
    Task<IReadOnlyList<LowStockProductDto>> GetLowStockProductsAsync(Guid storeId);
    Task<CheckAvailabilityResponse> CheckAvailabilityAsync(CheckAvailabilityRequest request);
    Task<IReadOnlyList<VariantStoresResponse>> GetStoresByVariantIdsAsync(IEnumerable<Guid> variantIds);
}
