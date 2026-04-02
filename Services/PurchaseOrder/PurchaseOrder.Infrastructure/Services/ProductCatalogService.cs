using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using PurchaseOrder.Application.Common.Interfaces.Services;

namespace PurchaseOrder.Infrastructure.Services;

public class ProductCatalogService : IProductCatalogService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProductCatalogService> _logger;

    public ProductCatalogService(HttpClient httpClient, ILogger<ProductCatalogService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ProductVariantSnapshotDto?> GetVariantSnapshotAsync(Guid productVariantId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/internal/product-variants/{productVariantId}", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            var payload = await response.Content.ReadFromJsonAsync<ProductVariantResponse>(cancellationToken: cancellationToken);
            if (payload is null)
            {
                return null;
            }

            return new ProductVariantSnapshotDto
            {
                Id = payload.Id,
                ProductId = payload.ProductId,
                ProductName = payload.ProductName ?? string.Empty,
                SKU = payload.Sku ?? string.Empty,
                UnitPrice = payload.CurrentPrice,
                IsActive = payload.IsActive
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch product variant snapshot for {ProductVariantId}", productVariantId);
            return null;
        }
    }

    private sealed class ProductVariantResponse
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? Sku { get; set; }
        public decimal CurrentPrice { get; set; }
        public bool IsActive { get; set; }
    }
}
