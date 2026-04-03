using Inventory.Application.Features.Common.Dtos;

namespace Inventory.Application.Common.Interfaces.Services;

public interface IProfileDirectoryClient
{
    Task<IReadOnlyList<InspectorProfileDto>> GetActiveInspectorsByRegionAsync(
        string region,
        CancellationToken cancellationToken = default);
}
