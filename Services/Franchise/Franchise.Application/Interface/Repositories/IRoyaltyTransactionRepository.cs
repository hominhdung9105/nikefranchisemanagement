using Franchise.Domain.Entities;

namespace Franchise.Application.Interface.Repositories
{
    public interface IRoyaltyTransactionRepository
    {
        Task<decimal> GetTotalRoyaltyByPeriodAsync(string period);
        Task<decimal> GetRoyaltyByFranchiseeAndPeriodAsync(Guid franchiseeId, string period);
        Task CreateRoyaltyTransactionAsync(RoyaltyTransaction transaction);
    }
}
