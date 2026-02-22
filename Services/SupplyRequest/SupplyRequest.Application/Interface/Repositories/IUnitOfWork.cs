using System;

namespace SupplyRequest.Application.Interface.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        ISupplyRequestRepository SupplyRequests { get; }
        ISupplyRequestItemRepository SupplyRequestItems { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
