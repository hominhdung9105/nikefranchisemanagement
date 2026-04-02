using Franchise.Application.Interface.Repositories;
using Franchise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Franchise.Application.Features.Common.Dtos;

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

        public async Task<List<FranchiseeRoyaltyAggregateDto>> GetRoyaltySummaryAggregatesAsync(string currentPeriod, string currentYearPrefix)
        {
            return await _context.RoyaltyTransactions
                .AsNoTracking()
                .GroupBy(x => x.FranchiseeId)
                .Select(group => new FranchiseeRoyaltyAggregateDto
                {
                    FranchiseeId = group.Key,
                    RoyaltyThisMonth = group
                        .Where(x => x.Period == currentPeriod)
                        .Sum(x => x.RoyaltyAmount),
                    RoyaltyThisYear = group
                        .Where(x => x.Period.StartsWith(currentYearPrefix))
                        .Sum(x => x.RoyaltyAmount),
                    RoyaltyTotal = group.Sum(x => x.RoyaltyAmount),
                    LastPaymentDate = group.Max(x => (DateTime?)x.CreatedAt)
                })
                .ToListAsync();
        }

        public async Task<List<QuarterlyRevenueShareAggregateDto>> GetQuarterlyRevenueShareAggregatesAsync(int? year = null)
        {
            var query = _context.RoyaltyTransactions.AsNoTracking().AsQueryable();

            if (year.HasValue)
            {
                var yearPrefix = $"{year.Value:D4}-";
                query = query.Where(x => x.Period.StartsWith(yearPrefix));
            }

            var transactions = await query
                .Select(x => new
                {
                    x.FranchiseeId,
                    x.OrderAmount,
                    x.RoyaltyRate,
                    x.RoyaltyAmount,
                    x.Period
                })
                .ToListAsync();

            return transactions
                .Where(x => !string.IsNullOrWhiteSpace(x.Period) && x.Period.Length >= 7)
                .Select(x => new
                {
                    x.FranchiseeId,
                    Year = int.Parse(x.Period[..4]),
                    Month = int.Parse(x.Period.Substring(5, 2)),
                    x.OrderAmount,
                    x.RoyaltyRate,
                    x.RoyaltyAmount
                })
                .GroupBy(x => new
                {
                    x.FranchiseeId,
                    x.Year,
                    QuarterNumber = ((x.Month - 1) / 3) + 1
                })
                .Select(group => new QuarterlyRevenueShareAggregateDto
                {
                    FranchiseeId = group.Key.FranchiseeId,
                    Year = group.Key.Year,
                    QuarterNumber = group.Key.QuarterNumber,
                    TotalRevenue = group.Sum(x => x.OrderAmount),
                    NegotiatedRate = group.Any() ? group.Average(x => x.RoyaltyRate) : 0m,
                    AdminRevenue = group.Sum(x => x.RoyaltyAmount)
                })
                .ToList();
        }

        public async Task<Domain.Entities.RoyaltyTransaction?> GetByOrderIdAsync(Guid orderId)
        {
            return await _context.RoyaltyTransactions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OrderId == orderId);
        }

        public async Task CreateRoyaltyTransactionAsync(Domain.Entities.RoyaltyTransaction transaction)
        {
            await _context.RoyaltyTransactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }
    }
}
