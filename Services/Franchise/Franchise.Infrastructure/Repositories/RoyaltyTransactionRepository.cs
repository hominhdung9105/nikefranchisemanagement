using Franchise.Application.Interface.Repositories;
using Franchise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Franchise.Infrastructure.Repositories
{
    public class RoyaltyTransactionRepository : IRoyaltyTransactionRepository
    {
        private readonly FranchiseDbContext _context;

        public RoyaltyTransactionRepository(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetTotalRoyaltyByPeriodAsync(string period)
        {
            return await _context.RoyaltyTransactions
                .Where(x => x.Period == period)
                .SumAsync(x => x.RoyaltyAmount);
        }

        public async Task<decimal> GetRoyaltyByFranchiseeAndPeriodAsync(Guid franchiseeId, string period)
        {
            return await _context.RoyaltyTransactions
                .Where(x => x.FranchiseeId == franchiseeId && x.Period == period)
                .SumAsync(x => x.RoyaltyAmount);
        }

        public async Task CreateRoyaltyTransactionAsync(Domain.Entities.RoyaltyTransaction transaction)
        {
            await _context.RoyaltyTransactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }
    }
}
