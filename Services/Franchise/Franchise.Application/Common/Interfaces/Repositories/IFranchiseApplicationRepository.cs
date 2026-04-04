using Franchise.Application.Features.Common.Dtos;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Shared.Common.Dtos;

namespace Franchise.Application.Interface.Repositories
{
    public interface IFranchiseApplicationRepository
    {
        Task<PagedResult<FranchiseApplication>> GetApplicationsAsync(ApplicationFilterDto filter);
        Task<FranchiseApplication?> GetApplicationByIdAsync(Guid id);
        Task<FranchiseApplication?> GetApplicationByCodeAsync(string code);
        Task<bool> IsEmailExistsAsync(string email);
        Task CreateApplicationAsync(FranchiseApplication application);
        Task UpdateApplicationStatusAsync(Guid id, ApplicationStatus status, Guid reviewedBy, string? rejectReason = null);
        Task<int> CountByStatusAsync(ApplicationStatus status);
        Task<int> GetNextSequenceAsync(int year);

        Task<PagedResult<FranchiseApplication>> GetUnassignedApplicationsAsync(ApplicationPoolFilterDto filter);
        Task<bool> TryAssignConsultantAsync(Guid applicationId, Guid consultantId, DateTime assignedAt);
        Task<int> GetConsultantActiveApplicationsCountAsync(Guid consultantId);
        Task<Dictionary<Guid, int>> GetConsultantActiveApplicationsCountMapAsync(IReadOnlyCollection<Guid> consultantIds);
        Task CreateConsultationLogAsync(ConsultationLog log);
        Task UpdateApplicationStatusAsync(Guid id, ApplicationStatus status);
        Task<SiteInspection?> GetSiteInspectionByApplicationIdAsync(Guid applicationId);
        Task CreateSiteInspectionAsync(SiteInspection inspection);

        Task<FranchisePackage?> GetPackageByIdAsync(Guid packageId);
        Task CreatePackageSelectionAsync(PackageSelection selection);
        Task<PagedResult<FranchiseApplication>> GetApplicationsByConsultantIdAsync(Guid consultantId, ApplicationFilterDto filter);

        Task<FranchiseApplication?> GetApplicationDetailsAsync(Guid applicationId);
    }
}
