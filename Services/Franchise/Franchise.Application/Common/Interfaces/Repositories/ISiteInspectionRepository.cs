using Franchise.Application.Features.Common.Dtos;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Shared.Common.Dtos;

namespace Franchise.Application.Interface.Repositories
{
    public interface ISiteInspectionRepository
    {
        Task<PagedResult<SiteInspection>> GetSiteInspectionsAsync(SiteInspectionFilterDto filter);
        Task<SiteInspection?> GetByIdAsync(Guid id);
        Task<SiteInspection?> GetByApplicationIdAsync(Guid applicationId);
        Task UpdateStatusAsync(Guid id, InspectionStatus status, Guid reviewedBy, string? adminReviewNote);
    }
}
