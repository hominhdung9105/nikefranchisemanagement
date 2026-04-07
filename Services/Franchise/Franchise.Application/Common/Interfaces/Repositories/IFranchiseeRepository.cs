using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Franchise.Application.Features.Common.Dtos;
using Shared.Common.Dtos;

namespace Franchise.Application.Interface.Repositories
{
    public interface IFranchiseeRepository
    {
        Task CreateFranchiseeAsync(Franchisee franchisee);
        Task<Franchisee?> GetFranchiseeByIdAsync(Guid id);
        Task<PagedResult<Franchisee>> GetFranchiseesAsync(FranchiseeFilterDto filter);
        Task<List<Franchisee>> GetAllFranchiseesAsync();
        Task<int> CountByStatusAsync(FranchiseeStatus status);
        Task<bool> UpdateUserIdAsync(Guid franchiseeId, Guid userId);
        Task<bool> UpdateStatusAsync(Guid franchiseeId, FranchiseeStatus status);
    }
}
