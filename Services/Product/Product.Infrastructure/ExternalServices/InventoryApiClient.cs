using System.Net.Http.Json;
using Product.Application.Dtos.ProductVariants.Responses;
using Product.Application.Interface.Services;

namespace Product.Infrastructure.ExternalServices
{
    public class InventoryApiClient : IInventoryApiClient
    {
        private readonly HttpClient _httpClient;

        public InventoryApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Dictionary<Guid, List<VariantStoreInfo>>> GetStoresByVariantIdsAsync(IEnumerable<Guid> variantIds)
        {
            var variantList = variantIds.ToList();
            if (variantList.Count == 0)
                return new Dictionary<Guid, List<VariantStoreInfo>>();

            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/inventory/variants/stores", variantList);
                response.EnsureSuccessStatusCode();

                var results = await response.Content.ReadFromJsonAsync<List<VariantStoresDto>>();
                if (results is null)
                    return new Dictionary<Guid, List<VariantStoreInfo>>();

                return results.ToDictionary(
                    r => r.VariantId,
                    r => r.Stores.Select(s => new VariantStoreInfo
                    {
                        StoreId = s.StoreId,
                        StoreName = s.StoreName
                    }).ToList());
            }
            catch
            {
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
