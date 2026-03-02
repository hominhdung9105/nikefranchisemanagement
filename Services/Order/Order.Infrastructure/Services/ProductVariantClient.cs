using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Order.Application.Dtos.ExternalServices;
using Order.Application.Interface.Services;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Order.Infrastructure.Services
{
    public class ProductVariantClient : IProductVariantClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProductVariantClient> _logger;
        private readonly string _productServiceUrl;

        public ProductVariantClient(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<ProductVariantClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _productServiceUrl = configuration["ExternalServices:ProductService:Url"] 
                ?? "http://localhost:5001";
        }

        public async Task<ProductVariantDto?> GetProductVariantByIdAsync(Guid variantId)
        {
            try
            {
                _logger.LogInformation("Fetching ProductVariant {VariantId} from Product Service", variantId);

                var response = await _httpClient.GetAsync($"{_productServiceUrl}/api/ProductVariant/{variantId}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Product Service returned {StatusCode} for variant {VariantId}", 
                        response.StatusCode, variantId);
                    return null;
                }

                var variantResponse = await response.Content.ReadFromJsonAsync<ProductVariantResponse>();
                if (variantResponse == null)
                {
                    _logger.LogWarning("Failed to deserialize ProductVariant response for {VariantId}", variantId);
                    return null;
                }

                // Map to our DTO
                return new ProductVariantDto
                {
                    Id = variantResponse.Id,
                    ProductId = variantResponse.ProductId,
                    Color = variantResponse.Color,
                    Size = variantResponse.Size,
                    Sku = variantResponse.Sku,
                    CurrentPrice = variantResponse.CurrentPrice,
                    IsActive = variantResponse.IsActive,
                    ProductName = variantResponse.ProductName ?? string.Empty
                };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error when calling Product Service for variant {VariantId}", variantId);
                throw new InvalidOperationException("Unable to connect to Product Service", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching ProductVariant {VariantId} from Product Service", variantId);
                throw;
            }
        }

        // Response model matching Product Service API
        private class ProductVariantResponse
        {
            public Guid Id { get; set; }
            public Guid ProductId { get; set; }
            public string Color { get; set; } = string.Empty;
            public string Size { get; set; } = string.Empty;
            public string Sku { get; set; } = string.Empty;
            public decimal CurrentPrice { get; set; }
            public bool IsActive { get; set; }
            public string? ProductName { get; set; }
        }
    }
}
