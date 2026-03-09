namespace Franchise.Application.Interface.Repositories
{
    public interface IRoyaltyTransactionRepository
    {
        Task<decimal> GetTotalRoyaltyByPeriodAsync(string period);
    }
}
