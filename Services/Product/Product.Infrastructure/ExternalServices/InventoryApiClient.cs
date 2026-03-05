using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Product.Application.Dtos.ProductVariants.Responses;
using Product.Application.Interface.Services;

namespace Product.Infrastructure.ExternalServices
{
    public class InventoryApiClient : IInventoryApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<InventoryApiClient> _logger;

        public InventoryApiClient(HttpClient httpClient, ILogger<InventoryApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<Dictionary<Guid, List<VariantStoreInfo>>> GetStoresByVariantIdsAsync(IEnumerable<Guid> variantIds)
        {
            var variantList = variantIds.ToList();
            if (variantList.Count == 0)
                return new Dictionary<Guid, List<VariantStoreInfo>>();

            try
            {
                _logger.LogInformation("Calling Inventory API: {BaseUrl}api/inventory/variants/stores with {Count} variants",
                    _httpClient.BaseAddress, variantList.Count);

                var response = await _httpClient.PostAsJsonAsync("api/inventory/variants/stores", variantList);
                response.EnsureSuccessStatusCode();

                var results = await response.Content.ReadFromJsonAsync<List<VariantStoresDto>>();
                if (results is null)
                {
                    _logger.LogWarning("Inventory API returned null response");
                    return new Dictionary<Guid, List<VariantStoreInfo>>();
                }

                _logger.LogInformation("Inventory API returned {Count} variant-store mappings", results.Count);

                return results.ToDictionary(
                    r => r.VariantId,
                    r => r.Stores.Select(s => new VariantStoreInfo
                    {
                        StoreId = s.StoreId,
                        StoreName = s.StoreName
                    }).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to call Inventory API at {BaseUrl}. Error: {Message}",
                    _httpClient.BaseAddress, ex.Message);
                return new Dictionary<Guid, List<VariantStoreInfo>>();
            }
        }

        private class VariantStoresDto
        {
            public Guid VariantId { get; set; }
            public List<StoreDto> Stores { get; set; } = new();
        }

        private class StoreDto
        {
            public Guid StoreId { get; set; }
            public string StoreName { get; set; } = string.Empty;
        }
    }
}
