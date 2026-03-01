using System;

namespace Inventory.Application.Interface.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IStoreRepository Stores { get; }
        IStoreInventoryRepository StoreInventories { get; }
        IInventoryTransactionRepository InventoryTransactions { get; }
        IStockReservationRepository StockReservations { get; }
        IProcessedEventRepository ProcessedEvents { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
