using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.Domain.Entities;
using Franchise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Franchise.Infrastructure.Repositories
{
    public class ConstructionProgressRepository : IConstructionProgressRepository
    {
        private readonly FranchiseDbContext _context;

        public ConstructionProgressRepository(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task<Franchise.Domain.Entities.ConstructionProgress?> GetByIdAsync(Guid id)
            => await _context.ConstructionProgresses.FindAsync(id);

        public async Task<IReadOnlyList<Franchise.Domain.Entities.ConstructionProgress>> GetByStoreIdAsync(Guid storeId)
            => await _context.ConstructionProgresses
                        .Where(p => p.StoreId == storeId)
                        .ToListAsync();

        public async Task<IReadOnlyList<Franchise.Domain.Entities.ConstructionProgress>> GetByStoreIdsAsync(IEnumerable<Guid> storeIds)
        {
            var ids = storeIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return Array.Empty<Franchise.Domain.Entities.ConstructionProgress>();
            }

            return await _context.ConstructionProgresses
                .Where(p => ids.Contains(p.StoreId))
                .ToListAsync();
        }

        public async Task AddAsync(Franchise.Domain.Entities.ConstructionProgress progress)
        {
            await _context.ConstructionProgresses.AddAsync(progress);
        }

        public Task UpdateAsync(Franchise.Domain.Entities.ConstructionProgress progress)
        {
            _context.ConstructionProgresses.Update(progress);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Franchise.Domain.Entities.ConstructionProgress progress)
        {
            _context.ConstructionProgresses.Remove(progress);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => await _context.SaveChangesAsync(cancellationToken);
    }
}
