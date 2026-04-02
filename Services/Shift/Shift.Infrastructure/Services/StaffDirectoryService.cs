using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Shift.Application.Common.Interfaces;

namespace Shift.Infrastructure.Services;

public class StaffDirectoryService(HttpClient httpClient, ILogger<StaffDirectoryService> logger) : IStaffDirectoryService
{
    public async Task<bool> IsStaffInStoreAsync(Guid storeId, Guid staffUserId, CancellationToken cancellationToken)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync(
                "/api/internal/users/store-membership/check",
                new
                {
                    UserId = staffUserId,
                    StoreId = storeId
                },
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "Store membership lookup failed for staff {StaffUserId} in store {StoreId}. StatusCode={StatusCode}",
                    staffUserId,
                    storeId,
                    (int)response.StatusCode);
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<StoreMembershipLookupDto>(cancellationToken);
            return result?.IsMember == true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to validate staff {StaffUserId} in store {StoreId}", staffUserId, storeId);
            return false;
        }
    }

    private sealed class StoreMembershipLookupDto
    {
        public bool IsMember { get; set; }
    }
}
