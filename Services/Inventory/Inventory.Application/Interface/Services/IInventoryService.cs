using Inventory.Application.DTOs;
using Shared.Common.Dtos;

namespace Inventory.Application.Interface.Services;

public interface IInventoryService
{
    Task<IReadOnlyList<StockInventoryDto>> GetStoreInventoryAsync(Guid storeId);
    Task<PagedResult<StockInventoryDto>> SearchInventoryAsync(InventorySearchRequest request);
    Task<StockInventoryDto?> GetInventoryByVariantAsync(Guid storeId, Guid productVariantId);
    Task<OperationResult> UpdateInventoryAsync(Guid storeId, Guid productVariantId, UpdateStockRequest request, Guid userId);
    Task<CheckAvailabilityResponse> CheckAvailabilityAsync(CheckAvailabilityRequest request);
    Task<OperationResult> ReserveStockAsync(ReserveStockRequest request, Guid userId);
    Task<OperationResult> ReleaseStockAsync(ReleaseStockRequest request, Guid userId);
    Task<OperationResult> ConfirmExportAsync(ConfirmExportRequest request, Guid userId);
    Task<IReadOnlyList<VariantStoresResponse>> GetStoresByVariantIdsAsync(IEnumerable<Guid> variantIds);
}
