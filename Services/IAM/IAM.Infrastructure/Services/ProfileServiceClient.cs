using System.Net.Http.Json;
using IAM.Application.Common.Interfaces.Services;
using IAM.Application.Features.Common.Dtos.ProfileDtos;
using Microsoft.Extensions.Logging;
using Shared.Common;

namespace IAM.Infrastructure.Services;

public class ProfileServiceClient : IProfileServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProfileServiceClient> _logger;

    public ProfileServiceClient(HttpClient httpClient, ILogger<ProfileServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ProfileSummaryDto?> GetProfileSummaryAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var summaries = await GetProfileSummariesAsync(new[] { userId }, cancellationToken);
        return summaries.TryGetValue(userId, out var summary) ? summary : null;
    }

    public async Task<IReadOnlyDictionary<Guid, ProfileSummaryDto>> GetProfileSummariesAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken = default)
    {
        if (userIds.Count == 0)
            return new Dictionary<Guid, ProfileSummaryDto>();

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/api/internal/profiles/summaries/by-user-ids",
                new { UserIds = userIds },
                cancellationToken);
            response.EnsureSuccessStatusCode();

            var data = await response.Content.ReadFromJsonAsync<List<ProfileSummaryDto>>(cancellationToken: cancellationToken)
                       ?? new List<ProfileSummaryDto>();

            return data
                .Where(x => x.UserId != Guid.Empty)
                .GroupBy(x => x.UserId)
                .ToDictionary(x => x.Key, x => x.First());
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch profile summaries from Profile service.");
            return new Dictionary<Guid, ProfileSummaryDto>();
        }
    }

    public async Task<IReadOnlyList<StaffProfileDto>> GetStaffProfilesByStoreIdsAsync(
        IReadOnlyCollection<Guid> storeIds,
        CancellationToken cancellationToken = default)
    {
        if (storeIds.Count == 0)
            return Array.Empty<StaffProfileDto>();

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/api/internal/profiles/staff/by-stores",
                new { StoreIds = storeIds },
                cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<StaffProfileDto>>(cancellationToken: cancellationToken)
                   ?? new List<StaffProfileDto>();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch staff profiles by stores from Profile service.");
            return Array.Empty<StaffProfileDto>();
        }
    }

    public async Task<IReadOnlyList<StaffProfileDto>> GetStaffProfilesByFranchiseeAsync(
        Guid franchiseeId,
        CancellationToken cancellationToken = default)
    {
        if (franchiseeId == Guid.Empty)
            return Array.Empty<StaffProfileDto>();

        try
        {
            var response = await _httpClient.GetAsync(
                $"/api/internal/profiles/franchisee/{franchiseeId}/staff",
                cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<StaffProfileDto>>(cancellationToken: cancellationToken)
                   ?? new List<StaffProfileDto>();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch staff profiles for FranchiseeId={FranchiseeId}.", franchiseeId);
            return Array.Empty<StaffProfileDto>();
        }
    }

    public async Task<bool> CheckStoreMembershipAsync(
        Guid userId,
        Guid storeId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/api/internal/profiles/store-membership/check",
                new { UserId = userId, StoreId = storeId },
                cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<StoreMembershipCheckResponseDto>(
                cancellationToken: cancellationToken);
            return result?.IsMember == true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to check store membership. UserId={UserId}, StoreId={StoreId}", userId, storeId);
            return false;
        }
    }

    public async Task<bool> UpsertStaffProfileAsync(
        Guid userId,
        Guid storeId,
        Guid? franchiseeId,
        string fullName,
        string position,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/api/internal/profiles/staff",
                new
                {
                    UserId = userId,
                    StoreId = storeId,
                    FranchiseeId = franchiseeId,
                    FullName = fullName,
                    Position = position
                },
                cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>(cancellationToken: cancellationToken);
            return result?.Succeeded == true && result.Data;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to upsert staff profile for UserId={UserId}.", userId);
            return false;
        }
    }

    public async Task<bool> UpdateStaffProfileAsync(
        Guid userId,
        string? fullName,
        Guid? storeId,
        string? position,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"/api/internal/profiles/staff/{userId}",
                new
                {
                    FullName = fullName,
                    StoreId = storeId,
                    Position = position
                },
                cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>(cancellationToken: cancellationToken);
            return result?.Succeeded == true && result.Data;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to update staff profile for UserId={UserId}.", userId);
            return false;
        }
    }

    public async Task<bool> UpsertFranchiseeProfileAsync(
        Guid userId,
        Guid franchiseeId,
        string fullName,
        string? phoneNumber,
        string? nationalId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/api/internal/profiles/franchisees",
                new
                {
                    UserId = userId,
                    FranchiseeId = franchiseeId,
                    FullName = fullName,
                    PhoneNumber = phoneNumber,
                    NationalId = nationalId
                },
                cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>(cancellationToken: cancellationToken);
            return result?.Succeeded == true && result.Data;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to upsert franchisee profile. UserId={UserId}, FranchiseeId={FranchiseeId}", userId, franchiseeId);
            return false;
        }
    }

    public async Task<bool> LinkFranchiseeStoreAsync(
        Guid franchiseeId,
        Guid storeId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"/api/internal/profiles/franchisees/{franchiseeId}/store",
                new { StoreId = storeId },
                cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>(cancellationToken: cancellationToken);
            return result?.Succeeded == true && result.Data;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to link franchisee store. FranchiseeId={FranchiseeId}, StoreId={StoreId}", franchiseeId, storeId);
            return false;
        }
    }
}
