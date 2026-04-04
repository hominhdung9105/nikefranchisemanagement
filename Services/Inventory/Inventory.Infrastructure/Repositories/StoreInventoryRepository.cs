using Microsoft.EntityFrameworkCore;
using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Inventory.Infrastructure.Repositories
{
    public class StoreInventoryRepository : IStoreInventoryRepository
    {
        private readonly InventoryDbContext _context;

        public StoreInventoryRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<StoreInventory?> GetByIdAsync(Guid id)
        {
            return await _context.Inventories.FindAsync(id);
        }

        public async Task<IReadOnlyList<StoreInventory>> GetAllAsync()
        {
            return await _context.Inventories
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<StoreInventory> AddAsync(StoreInventory entity)
        {
            await _context.Inventories.AddAsync(entity);
            return entity;
        }

        public async Task AddRangeAsync(IReadOnlyCollection<StoreInventory> entities)
        {
            await _context.Inventories.AddRangeAsync(entities);
        }

        public async Task UpdateAsync(StoreInventory entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(StoreInventory entity)
        {
            _context.Inventories.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<int> CountByStoreIdAsync(Guid storeId)
        {
            return await _context.Inventories
                .CountAsync(i => i.StoreId == storeId);
        }

        public async Task<IReadOnlyList<StoreInventory>> GetInventoriesByStoreIdAsync(Guid storeId)
        {
            return await _context.Inventories
                .AsNoTracking()
                .Where(i => i.StoreId == storeId)
                .OrderBy(i => i.Quantity)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<StoreInventory>> GetInventoriesByStoreIdPagedAsync(Guid storeId, int page, int pageSize)
        {
            var normalizedPage = page <= 0 ? 1 : page;
            var normalizedPageSize = pageSize <= 0 ? 20 : pageSize;

            return await _context.Inventories
                .AsNoTracking()
                .Where(i => i.StoreId == storeId)
                .OrderByDescending(i => i.UpdatedAt)
                .Skip((normalizedPage - 1) * normalizedPageSize)
                .Take(normalizedPageSize)
                .ToListAsync();
        }

        public async Task<StoreInventory?> GetByStoreAndProductVariantAsync(Guid storeId, Guid productVariantId)
        {
            return await _context.Inventories
                .FirstOrDefaultAsync(i => i.StoreId == storeId && i.ProductVariantId == productVariantId);
        }

        public async Task<StoreInventory?> GetByVariantAndStoreAsync(Guid variantId, Guid storeId)
        {
            return await _context.Inventories
                .FirstOrDefaultAsync(i => i.ProductVariantId == variantId && i.StoreId == storeId);
        }

        public async Task<IReadOnlyList<StoreInventory>> GetLowStockInventoriesAsync(Guid? storeId = null)
        {
            var query = _context.Inventories
                .AsNoTracking()
                .Where(i => i.Quantity <= i.LowStockThreshold);

            if (storeId.HasValue)
            {
                query = query.Where(i => i.StoreId == storeId.Value);
            }

            return await query
                .Include(i => i.Store)
                .OrderBy(i => i.Quantity)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<StoreInventory>> GetByVariantIdsWithStoreAsync(IEnumerable<Guid> variantIds)
        {
            return await _context.Inventories
                .AsNoTracking()
                .Include(i => i.Store)
                .Where(i => variantIds.Contains(i.ProductVariantId) && i.Quantity > 0)
                .ToListAsync();
        }
    }
}
