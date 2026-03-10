using System.Net;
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
                    var payload = await response.Content.ReadAsStringAsync();

                    var wrapped = System.Text.Json.JsonSerializer.Deserialize<ApiResponseEnvelope<RoyaltyRateResponse>>(payload);
                    if (wrapped?.Succeeded == true && wrapped.Data != null)
                    {
                        return wrapped.Data.RoyaltyRate;
                    }

                    var rateResponse = System.Text.Json.JsonSerializer.Deserialize<RoyaltyRateResponse>(payload);
                    if (rateResponse != null)
                    {
                        return rateResponse.RoyaltyRate;
                    }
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
                // Try both route patterns while services are being standardized.
                var candidateRoutes = new[]
                {
                    $"/api/ProductVariant/{productVariantId}",
                    $"/api/products/variants/{productVariantId}"
                };

                foreach (var route in candidateRoutes)
                {
                    var response = await _httpClient.GetAsync(route);
                    if (!response.IsSuccessStatusCode)
                    {
                        continue;
                    }

                    var variant = await response.Content.ReadFromJsonAsync<ProductVariantResponse>();
                    if (variant == null)
                    {
                        continue;
                    }

                    if (!variant.IsActive)
                    {
                        return null;
                    }

                    return new ProductSnapshot
                    {
                        ProductName = variant.ProductName ?? string.Empty,
                        SKU = variant.Sku ?? string.Empty,
                        Color = variant.Color ?? string.Empty,
                        Size = variant.Size ?? string.Empty,
                        UnitPrice = variant.CurrentPrice
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch product snapshot for {ProductVariantId}", productVariantId);
            }
            return null;
        }

        public async Task<InventoryDeductionResult> DeductInventoryAndCreateTransactionAsync(Guid storeId, List<InventoryDeductItem> items)
        {
            try
            {
                var payload = new
                {
                    Items = items
                };

                // This endpoint in Inventory Service should implement Optimistic Locking using the provided RowVersion
                var response = await _httpClient.PostAsJsonAsync($"/api/inventory/stores/{storeId}/deduct-stock", payload);

                if (response.IsSuccessStatusCode)
                {
                    return new InventoryDeductionResult
                    {
                        Success = true,
                        Message = "Inventory deducted successfully"
                    };
                }

                var error = await response.Content.ReadFromJsonAsync<InventoryErrorResponse>();
                var message = error?.Message ?? $"Inventory deduction failed with status {(int)response.StatusCode}";
                var isVersionConflict = response.StatusCode == HttpStatusCode.Conflict;

                _logger.LogWarning(
                    "Inventory deduction failed. Status: {StatusCode}, Message: {Message}",
                    response.StatusCode,
                    message);

                return new InventoryDeductionResult
                {
                    Success = false,
                    IsVersionConflict = isVersionConflict,
                    Message = message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deduct inventory for Store {StoreId}", storeId);
                return new InventoryDeductionResult
                {
                    Success = false,
                    IsVersionConflict = false,
                    Message = "Failed to contact inventory service"
                };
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

        private class InventoryErrorResponse
        {
            public string? Message { get; set; }
        }

        private class ApiResponseEnvelope<T>
        {
            public bool Succeeded { get; set; }
            public string Message { get; set; } = string.Empty;
            public T? Data { get; set; }
        }

        private class ProductVariantResponse
        {
            public string? ProductName { get; set; }
            public string? Sku { get; set; }
            public string? Color { get; set; }
            public string? Size { get; set; }
            public decimal CurrentPrice { get; set; }
            public bool IsActive { get; set; }
        }
    }
}
