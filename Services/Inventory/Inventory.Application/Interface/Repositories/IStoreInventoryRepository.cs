using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Inventory.Application.Interface.Repositories
{
    public interface IStoreInventoryRepository
    {
        Task<StoreInventory?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<StoreInventory>> GetAllAsync();
        Task<StoreInventory> AddAsync(StoreInventory entity);
        Task UpdateAsync(StoreInventory entity);
        Task DeleteAsync(StoreInventory entity);
        Task<IReadOnlyList<StoreInventory>> GetInventoriesByStoreIdAsync(Guid storeId);
        Task<StoreInventory?> GetByStoreAndProductVariantAsync(Guid storeId, Guid productVariantId);
        Task<StoreInventory?> GetByVariantAndStoreAsync(Guid variantId, Guid storeId);
        Task<IReadOnlyList<StoreInventory>> GetLowStockInventoriesAsync(Guid? storeId = null);
        Task<IReadOnlyList<StoreInventory>> GetByVariantIdsWithStoreAsync(IEnumerable<Guid> variantIds);
    }
}
