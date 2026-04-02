using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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
                var response = await _httpClient.GetAsync($"/api/franchisees/{franchiseeId}/active-contract-rate");
                if (response.IsSuccessStatusCode)
                {
                    var payload = await response.Content.ReadAsStringAsync();

                    var wrapped = System.Text.Json.JsonSerializer.Deserialize<ApiResponseEnvelope<RoyaltyRateResponse>>(payload);
                    if (wrapped?.Succeeded == true && wrapped.Data != null)
                        return wrapped.Data.RoyaltyRate;

                    var rateResponse = System.Text.Json.JsonSerializer.Deserialize<RoyaltyRateResponse>(payload);
                    if (rateResponse != null)
                        return rateResponse.RoyaltyRate;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch royalty rate.");
            }

            return 8.0m;
        }

        public async Task<ProductSnapshot?> GetProductSnapshotAsync(Guid productVariantId)
        {
            try
            {
                var candidateRoutes = new[]
                {
                    $"/api/internal/product-variants/{productVariantId}",
                    $"/api/productvariant/{productVariantId}",
                    $"/api/ProductVariant/{productVariantId}",
                    $"/api/products/variants/{productVariantId}"
                };

                foreach (var route in candidateRoutes)
                {
                    var response = await _httpClient.GetAsync(route);
                    if (!response.IsSuccessStatusCode)
                        continue;

                    var json = await response.Content.ReadAsStringAsync();
                    var variant = TryParseProductVariant(json);
                    if (variant == null || !variant.IsActive)
                        continue;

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

        private static ProductVariantResponse? TryParseProductVariant(string json)
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var wrapped = JsonSerializer.Deserialize<ApiResponseEnvelope<ProductVariantResponse>>(json, options);
            if (wrapped?.Succeeded == true && wrapped.Data != null)
                return wrapped.Data;
            return JsonSerializer.Deserialize<ProductVariantResponse>(json, options);
        }

        public async Task<InventoryDeductionResult> DeductInventoryAndCreateTransactionAsync(
            Guid storeId,
            List<InventoryDeductItem> items,
            Guid? referenceId = null,
            string? referenceType = null)
        {
            try
            {
                var payload = new
                {
                    ReferenceId = referenceId,
                    ReferenceType = referenceType,
                    Items = items
                };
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

                _logger.LogWarning("Inventory deduction failed. Status: {StatusCode}, Message: {Message}", response.StatusCode, message);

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

        public async Task<bool> RestoreInventoryAsync(Guid storeId, Guid userId, List<InventoryDeductItem> items)
        {
            try
            {
                var payload = new
                {
                    ReferenceId = (Guid?)null,
                    ReferenceType = "OrderRollback",
                    Items = items.Select(i => new { i.ProductVariantId, Quantity = i.Quantity }).ToList()
                };
                var response = await _httpClient.PostAsJsonAsync($"/api/inventory/stores/{storeId}/add-stock", payload);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to restore inventory for Store {StoreId}", storeId);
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
