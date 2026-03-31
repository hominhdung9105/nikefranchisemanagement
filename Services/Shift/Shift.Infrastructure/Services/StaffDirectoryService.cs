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
                "/api/internal/users/staff/by-stores",
                new
                {
                    StoreIds = new[] { storeId },
                    Role = "Staff",
                    Page = 1,
                    PageSize = 1000
                },
                cancellationToken);

            if (!response.IsSuccessStatusCode)
                return false;

            var staff = await response.Content.ReadFromJsonAsync<List<StaffLookupDto>>(cancellationToken);
            return staff?.Any(x => x.UserId == staffUserId && x.StoreId == storeId) == true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to validate staff {StaffUserId} in store {StoreId}", staffUserId, storeId);
            return false;
        }
    }

    private sealed class StaffLookupDto
    {
        public Guid UserId { get; set; }
        public Guid StoreId { get; set; }
    }
}
