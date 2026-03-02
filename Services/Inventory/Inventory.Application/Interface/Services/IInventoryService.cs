using Inventory.Application.DTOs;

namespace Inventory.Application.Interface.Services;

public interface IInventoryService
{
    Task<IReadOnlyList<StockInventoryDto>> GetStoreInventoryAsync(Guid storeId);
    Task<StockInventoryDto?> GetInventoryByVariantAsync(Guid storeId, Guid productVariantId);
    Task<OperationResult> UpdateInventoryAsync(Guid storeId, Guid productVariantId, UpdateStockRequest request, Guid userId);
    Task<CheckAvailabilityResponse> CheckAvailabilityAsync(CheckAvailabilityRequest request);
    Task<OperationResult> ReserveStockAsync(ReserveStockRequest request, Guid userId);
    Task<OperationResult> ReleaseStockAsync(ReleaseStockRequest request, Guid userId);
    Task<OperationResult> ConfirmExportAsync(ConfirmExportRequest request, Guid userId);
}
