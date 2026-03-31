namespace Inventory.Application.Common.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IStoreRepository Stores { get; }
    IInspectorProfileRepository InspectorProfiles { get; }
    IStoreInventoryRepository StoreInventories { get; }
    IInventoryTransactionRepository InventoryTransactions { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
