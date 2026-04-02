using Inventory.Domain.Entities;

namespace Inventory.Application.Common.Interfaces;

public interface IInspectorProfileRepository
{
    Task<InspectorProfile?> GetByUserIdAsync(Guid userId);
    Task<IReadOnlyList<InspectorProfile>> GetActiveByRegionAsync(string region);
    Task AddAsync(InspectorProfile entity);
    Task UpdateAsync(InspectorProfile entity);
}
