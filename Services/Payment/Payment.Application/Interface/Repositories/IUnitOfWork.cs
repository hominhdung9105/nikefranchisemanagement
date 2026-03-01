using System;

namespace Payment.Application.Interface.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IPaymentRepository Payments { get; }
        IRefundRepository Refunds { get; }
        IProcessedEventRepository ProcessedEvents { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
