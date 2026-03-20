using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using Shared.Common.Dtos;
using Inventory.Application.DTOs;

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
        Task<IReadOnlyList<Store>> GetByFranchiseeIdAsync(Guid franchiseeId);
        Task<int> CountOperationalByFranchiseeAsync(Guid franchiseeId);
        Task<bool> ValidateStoreOwnershipAsync(Guid storeId, Guid franchiseeId);
        Task<Store?> GetStoreWithStatusAsync(Guid storeId);
        Task<PagedResult<Store>> SearchStoresAsync(AdminStoreSearchRequest request);
    }
}
