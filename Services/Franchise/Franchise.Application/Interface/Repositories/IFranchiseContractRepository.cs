using Franchise.Domain.Entities;
using Franchise.Domain.Enums;

namespace Franchise.Application.Interface.Repositories
{
    public interface IFranchiseContractRepository
    {
        Task CreateContractAsync(FranchiseContract contract);
        Task<bool> HasActiveContractAsync(Guid franchiseeId);
        Task<int> GetNextSequenceAsync(int year);
        Task<FranchiseContract?> GetContractByIdAsync(Guid id);
        Task<List<FranchiseContract>> GetContractsByFranchiseeIdAsync(Guid franchiseeId);
        Task<FranchiseContract?> GetActiveContractByFranchiseeIdAsync(Guid franchiseeId, DateTime atUtc);
        Task UpdateContractSignedByFranchiseeAsync(Guid id, string signatureData);
        Task UpdateContractStatusAsync(Guid id, ContractStatus status, string? rejectReason = null);
        Task UpdateContractAsync(FranchiseContract contract);
    }
}
