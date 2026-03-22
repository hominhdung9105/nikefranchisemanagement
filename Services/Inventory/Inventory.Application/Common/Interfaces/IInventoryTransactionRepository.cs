using Inventory.Domain.Entities;
using Inventory.Domain.Enums;

namespace Inventory.Application.Common.Interfaces;

public interface IInventoryTransactionRepository
{
    Task<InventoryTransaction?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<InventoryTransaction>> GetAllAsync();
    Task<InventoryTransaction> AddAsync(InventoryTransaction entity);
    Task UpdateAsync(InventoryTransaction entity);
    Task DeleteAsync(InventoryTransaction entity);
    Task<IReadOnlyList<InventoryTransaction>> GetTransactionsByStoreIdAsync(Guid storeId);
    Task<IReadOnlyList<InventoryTransaction>> GetTransactionsByProductVariantIdAsync(Guid productVariantId);
    Task<IReadOnlyList<InventoryTransaction>> GetTransactionsByTypeAsync(InventoryTransactionType type);
    Task<IReadOnlyList<InventoryTransaction>> GetTransactionsByReferenceAsync(string referenceType, Guid referenceId);
}
