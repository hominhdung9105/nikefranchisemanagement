using Franchise.Domain.Entities;

namespace Franchise.Application.Interface.Repositories
{
    public interface IFranchiseContractRepository
    {
        Task CreateContractAsync(FranchiseContract contract);
        Task<bool> HasActiveContractAsync(Guid franchiseeId);
        Task<int> GetNextSequenceAsync(int year);
        Task<FranchiseContract?> GetByIdAsync(Guid id);
        Task UpdateContractAsync(FranchiseContract contract);
    }
}
