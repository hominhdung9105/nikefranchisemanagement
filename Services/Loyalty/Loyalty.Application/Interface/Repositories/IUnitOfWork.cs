using System;

namespace Loyalty.Application.Interface.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        ILoyaltyTierRepository LoyaltyTiers { get; }
        ILoyaltyAccountRepository LoyaltyAccounts { get; }
        IPointTransactionRepository PointTransactions { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
