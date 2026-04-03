using System.Net.Http.Json;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using Microsoft.Extensions.Logging;

namespace Franchise.Infrastructure.Services;

public class ProfileServiceClient : IProfileServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProfileServiceClient> _logger;

    public ProfileServiceClient(HttpClient httpClient, ILogger<ProfileServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ConsultantProfileDto?> GetConsultantProfileAsync(
        Guid consultantId,
        CancellationToken cancellationToken = default)
    {
        if (consultantId == Guid.Empty)
        {
            return null;
        }

        try
        {
            var response = await _httpClient.GetAsync(
                $"api/internal/profiles/consultants/{consultantId}",
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<ConsultantProfileDto>(
                cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch consultant profile. ConsultantId={ConsultantId}", consultantId);
            return null;
        }
    }

    public async Task<IReadOnlyList<ConsultantProfileDto>> GetActiveConsultantProfilesByRegionAsync(
        string region,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(region))
        {
            return Array.Empty<ConsultantProfileDto>();
        }

        try
        {
            var response = await _httpClient.GetAsync(
                $"api/internal/profiles/consultants/active?region={Uri.EscapeDataString(region.Trim())}",
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return Array.Empty<ConsultantProfileDto>();
            }

            return await response.Content.ReadFromJsonAsync<List<ConsultantProfileDto>>(
                cancellationToken: cancellationToken)
                ?? new List<ConsultantProfileDto>();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch active consultants by region. Region={Region}", region);
            return Array.Empty<ConsultantProfileDto>();
        }
    }
}
