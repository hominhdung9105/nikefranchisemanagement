using Inventory.Domain.Entities;
using Shared.Common.Dtos;
using Inventory.Application.Features.Common.Dtos;

namespace Inventory.Application.Common.Interfaces;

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
    Task<IReadOnlyList<Store>> GetByInspectorIdAsync(Guid inspectorId);
    Task<int> CountOperationalByFranchiseeAsync(Guid franchiseeId);
    Task<Dictionary<Guid, int>> CountOperationalByFranchiseesAsync(IReadOnlyCollection<Guid> franchiseeIds);
    Task<int> CountActiveStoresByInspectorAsync(Guid inspectorId);
    Task<Dictionary<Guid, int>> CountActiveStoresByInspectorsAsync(IReadOnlyCollection<Guid> inspectorIds);
    Task<bool> ValidateStoreOwnershipAsync(Guid storeId, Guid franchiseeId);
    Task<bool> ValidateStoreAssignmentAsync(Guid storeId, Guid inspectorId);
    Task<Store?> GetStoreWithStatusAsync(Guid storeId);
    Task<PagedResult<Store>> SearchStoresAsync(AdminStoreSearchRequest request);
}
