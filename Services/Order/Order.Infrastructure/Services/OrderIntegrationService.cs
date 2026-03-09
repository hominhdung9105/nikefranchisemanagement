using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Order.Application.Interface.Services;

namespace Order.Infrastructure.Services
{
    public class OrderIntegrationService : IOrderIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<OrderIntegrationService> _logger;

        public OrderIntegrationService(HttpClient httpClient, ILogger<OrderIntegrationService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<decimal> GetActiveFranchiseeRoyaltyRateAsync(Guid franchiseeId)
        {
            try
            {
                // This assumes Franchise Service exposes an endpoint to get the active contract's royalty rate
                var response = await _httpClient.GetAsync($"/api/franchisees/{franchiseeId}/active-contract-rate");
                if (response.IsSuccessStatusCode)
                {
                    var rateResponse = await response.Content.ReadFromJsonAsync<RoyaltyRateResponse>();
                    if (rateResponse != null) return rateResponse.RoyaltyRate;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch royalty rate.");
            }
            // Fallback or error if not reachable - real business logic might throw
            return 8.0m; 
        }

        public async Task<ProductSnapshot?> GetProductSnapshotAsync(Guid productVariantId)
        {
            try
            {
                // This assumes Product Service exposes variant details
                var response = await _httpClient.GetAsync($"/api/products/variants/{productVariantId}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ProductSnapshot>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch product snapshot for {ProductVariantId}", productVariantId);
            }
            return null;
        }

        public async Task<bool> DeductInventoryAndCreateTransactionAsync(Guid storeId, List<InventoryDeductItem> items)
        {
            try
            {
                var payload = new
                {
                    Items = items
                };

                // This endpoint in Inventory Service should implement Optimistic Locking using the provided RowVersion
                var response = await _httpClient.PostAsJsonAsync($"/api/inventory/stores/{storeId}/deduct-stock", payload);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Inventory deduction failed. Status: {StatusCode}", response.StatusCode);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deduct inventory for Store {StoreId}", storeId);
                return false;
            }
        }

        public async Task<bool> SubmitRoyaltyTransactionAsync(Guid franchiseeId, Guid orderId, decimal royaltyFee, string period)
        {
            try
            {
                var payload = new
                {
                    FranchiseeId = franchiseeId,
                    ReferenceId = orderId,
                    RoyaltyFee = royaltyFee,
                    Period = period
                };

                var response = await _httpClient.PostAsJsonAsync($"/api/franchisee/royalty-transactions", payload);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to submit royalty transaction.");
                return false;
            }
        }

        private class RoyaltyRateResponse
        {
            public decimal RoyaltyRate { get; set; }
        }
    }
}
