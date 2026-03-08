using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Inventory.Application.Interface.Repositories
{
    public interface IStoreRepository
    {
        Task<Store?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Store>> GetAllAsync();
        Task<Store> AddAsync(Store entity);
        Task UpdateAsync(Store entity);
        Task DeleteAsync(Store entity);
        Task<IReadOnlyList<Store>> GetActiveStoresAsync();
        Task<Store?> GetStoreWithInventoriesAsync(Guid id);
        Task<bool> ExistsByNameAsync(string name);
        Task<bool> ExistsByContractIdAsync(Guid contractId);
    }
}
