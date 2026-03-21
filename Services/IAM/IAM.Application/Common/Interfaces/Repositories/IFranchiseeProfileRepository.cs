using IAM.Domain.Entities;

namespace IAM.Application.Common.Interfaces.Repositories;

public interface IFranchiseeProfileRepository
{
    Task AddAsync(FranchiseeProfile profile);
    Task<FranchiseeProfile?> GetByUserIdAsync(Guid userId);
    Task<FranchiseeProfile?> GetByFranchiseeIdAsync(Guid franchiseeId);
    Task<bool> UpdateStoreIdAsync(Guid franchiseeId, Guid storeId);
}
