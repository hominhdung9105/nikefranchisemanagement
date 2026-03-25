using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using PurchaseOrder.Application.Common.Interfaces.Services;

namespace PurchaseOrder.Infrastructure.Services
{
    public class InventoryIntegrationService : IInventoryIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<InventoryIntegrationService> _logger;

        public InventoryIntegrationService(HttpClient httpClient, ILogger<InventoryIntegrationService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<bool> AddStockAsync(Guid storeId, Guid purchaseOrderId, List<StockUpdateItem> items)
        {
            try
            {
                var payload = new
                {
                    ReferenceId = purchaseOrderId,
                    ReferenceType = "PURCHASE_ORDER",
                    Items = items.Select(i => new { i.ProductVariantId, i.Quantity }).ToList()
                };

                // The Inventory Service API URL will be configured via HttpClient base address
                var response = await _httpClient.PostAsJsonAsync($"/api/inventory/stores/{storeId}/add-stock", payload);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to add stock via Inventory Service. Status: {StatusCode}", response.StatusCode);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while calling Inventory Service to add stock.");
                return false;
            }
        }

        public async Task<StoreSnapshotDto?> GetStoreByIdAsync(Guid storeId, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/internal/stores/{storeId}", cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get store {StoreId} via Inventory Service. Status: {StatusCode}", storeId, response.StatusCode);
                    return null;
                }

                return await response.Content.ReadFromJsonAsync<StoreSnapshotDto>(cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while calling Inventory Service to get store {StoreId}.", storeId);
                return null;
            }
        }
    }
}
