using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories
{
    public class InspectorProfileRepository : IInspectorProfileRepository
    {
        private readonly InventoryDbContext _context;

        public InspectorProfileRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<InspectorProfile?> GetByUserIdAsync(Guid userId)
        {
            return await _context.InspectorProfiles.FindAsync(userId);
        }

        public async Task<IReadOnlyList<InspectorProfile>> GetActiveByRegionAsync(string region)
        {
            var normalizedRegion = region.Trim().ToLowerInvariant();

            return await _context.InspectorProfiles
                .Where(x => x.IsActive && x.Region.ToLower() == normalizedRegion)
                .OrderBy(x => x.UserId)
                .ToListAsync();
        }

        public async Task AddAsync(InspectorProfile entity)
        {
            await _context.InspectorProfiles.AddAsync(entity);
        }

        public async Task UpdateAsync(InspectorProfile entity)
        {
            _context.InspectorProfiles.Update(entity);
            await Task.CompletedTask;
        }
    }
}
