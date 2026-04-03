using System.Net.Http.Json;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Application.Features.Common.Dtos;
using Microsoft.Extensions.Logging;

namespace Inventory.Infrastructure.ExternalServices;

public class ProfileDirectoryClient : IProfileDirectoryClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProfileDirectoryClient> _logger;

    public ProfileDirectoryClient(HttpClient httpClient, ILogger<ProfileDirectoryClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IReadOnlyList<InspectorProfileDto>> GetActiveInspectorsByRegionAsync(
        string region,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(region))
            return Array.Empty<InspectorProfileDto>();

        try
        {
            var response = await _httpClient.GetAsync(
                $"/api/internal/profiles/inspectors/active?region={Uri.EscapeDataString(region)}",
                cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<InspectorProfileDto>>(cancellationToken: cancellationToken)
                   ?? new List<InspectorProfileDto>();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch active inspector profiles for region {Region}.", region);
            return Array.Empty<InspectorProfileDto>();
        }
    }
}
