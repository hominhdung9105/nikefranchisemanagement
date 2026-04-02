using Franchise.Domain.Entities;
using Franchise.Application.Features.Common.Dtos;

namespace Franchise.Application.Interface.Repositories
{
    public interface IRoyaltyTransactionRepository
    {
        Task<decimal> GetTotalRoyaltyByPeriodAsync(string period);
        Task<decimal> GetRoyaltyByFranchiseeAndPeriodAsync(Guid franchiseeId, string period);
        Task<List<FranchiseeRoyaltyAggregateDto>> GetRoyaltySummaryAggregatesAsync(string currentPeriod, string currentYearPrefix);
        Task<List<QuarterlyRevenueShareAggregateDto>> GetQuarterlyRevenueShareAggregatesAsync(int? year = null);
        Task<RoyaltyTransaction?> GetByOrderIdAsync(Guid orderId);
        Task CreateRoyaltyTransactionAsync(RoyaltyTransaction transaction);
    }
}
