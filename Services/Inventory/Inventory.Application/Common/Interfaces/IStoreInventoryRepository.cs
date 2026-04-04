using Inventory.Domain.Entities;

namespace Inventory.Application.Common.Interfaces;

public interface IStoreInventoryRepository
{
    Task<StoreInventory?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<StoreInventory>> GetAllAsync();
    Task<StoreInventory> AddAsync(StoreInventory entity);
    Task AddRangeAsync(IReadOnlyCollection<StoreInventory> entities);
    Task UpdateAsync(StoreInventory entity);
    Task DeleteAsync(StoreInventory entity);
    Task<int> CountByStoreIdAsync(Guid storeId);
    Task<IReadOnlyList<StoreInventory>> GetInventoriesByStoreIdAsync(Guid storeId);
    Task<IReadOnlyList<StoreInventory>> GetInventoriesByStoreIdPagedAsync(Guid storeId, int page, int pageSize);
    Task<StoreInventory?> GetByStoreAndProductVariantAsync(Guid storeId, Guid productVariantId);
    Task<StoreInventory?> GetByVariantAndStoreAsync(Guid variantId, Guid storeId);
    Task<IReadOnlyList<StoreInventory>> GetLowStockInventoriesAsync(Guid? storeId = null);
    Task<IReadOnlyList<StoreInventory>> GetByVariantIdsWithStoreAsync(IEnumerable<Guid> variantIds);
}
