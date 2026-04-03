using Franchise.Application.Features.Common.Dtos;

namespace Franchise.Application.Interface.Services;

public interface IProfileServiceClient
{
    Task<ConsultantProfileDto?> GetConsultantProfileAsync(
        Guid consultantId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ConsultantProfileDto>> GetActiveConsultantProfilesByRegionAsync(
        string region,
        CancellationToken cancellationToken = default);
}
