using System;

namespace Order.Application.Interface.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IOrderRepository Orders { get; }
        IOrderItemRepository OrderItems { get; }
        IReturnRequestRepository ReturnRequests { get; }
        IReturnRequestItemRepository ReturnRequestItems { get; }
        IOrderStatusHistoryRepository OrderStatusHistories { get; }
        ICartRepository Carts { get; }
        ICartItemRepository CartItems { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
