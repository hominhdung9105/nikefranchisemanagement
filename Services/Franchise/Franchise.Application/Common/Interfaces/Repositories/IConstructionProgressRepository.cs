using Franchise.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Franchise.Application.Common.Interfaces.Repositories
{
    public interface IConstructionProgressRepository
    {
        Task<Franchise.Domain.Entities.ConstructionProgress?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Franchise.Domain.Entities.ConstructionProgress>> GetByStoreIdAsync(Guid storeId);
        Task<IReadOnlyList<Franchise.Domain.Entities.ConstructionProgress>> GetByStoreIdsAsync(IEnumerable<Guid> storeIds);
        Task AddAsync(Franchise.Domain.Entities.ConstructionProgress progress);
        Task UpdateAsync(Franchise.Domain.Entities.ConstructionProgress progress);
        Task DeleteAsync(Franchise.Domain.Entities.ConstructionProgress progress);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
