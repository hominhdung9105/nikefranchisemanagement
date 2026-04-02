using System.Net;
using System.Net.Http.Json;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Application.Features.Common.Dtos;
using Microsoft.Extensions.Logging;
using Shared.Common;

namespace Inventory.Infrastructure.ExternalServices;

public class ProductCatalogClient : IProductCatalogClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProductCatalogClient> _logger;

    public ProductCatalogClient(HttpClient httpClient, ILogger<ProductCatalogClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ProductVariantDetailsDto?> GetVariantByIdAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/internal/product-variants/{variantId}", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductVariantDetailsDto>(cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch product variant {VariantId} from Product service.", variantId);
            return null;
        }
    }

    public async Task<ProductDetailsDto?> GetProductByIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/product/{productId}", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<ProductDetailsDto>>(cancellationToken: cancellationToken);
            return result?.Data;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch product {ProductId} from Product service.", productId);
            return null;
        }
    }

    public async Task<IReadOnlyList<ProductVariantInventoryMetadataDto>> GetVariantsByIdsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken cancellationToken = default)
    {
        if (variantIds.Count == 0)
        {
            return Array.Empty<ProductVariantInventoryMetadataDto>();
        }

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/api/internal/product-variants/batch",
                new { VariantIds = variantIds },
                cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<ProductVariantInventoryMetadataDto>>(cancellationToken: cancellationToken)
                   ?? new List<ProductVariantInventoryMetadataDto>();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch product variant metadata batch from Product service.");
            return Array.Empty<ProductVariantInventoryMetadataDto>();
        }
    }

    public async Task<IReadOnlyList<Guid>> GetAllVariantIdsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/internal/product-variants/all", cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Guid>>(cancellationToken: cancellationToken)
                   ?? new List<Guid>();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch product variant ids from Product service.");
            return Array.Empty<Guid>();
        }
    }

    public async Task<IReadOnlyList<Guid>> GetAllActiveVariantIdsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/internal/product-variants", cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Guid>>(cancellationToken: cancellationToken)
                   ?? new List<Guid>();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch active product variant ids from Product service.");
            return Array.Empty<Guid>();
        }
    }
}
