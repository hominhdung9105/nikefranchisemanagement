using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Franchise.Application.Dtos;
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
    }
}
