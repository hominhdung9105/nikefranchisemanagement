using Microsoft.EntityFrameworkCore;
using Inventory.Application.Interface.Repositories;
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
            return await _context.Inventories.ToListAsync();
        }

        public async Task<StoreInventory> AddAsync(StoreInventory entity)
        {
            await _context.Inventories.AddAsync(entity);
            return entity;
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

        public async Task<IReadOnlyList<StoreInventory>> GetInventoriesByStoreIdAsync(Guid storeId)
        {
            return await _context.Inventories
                .Where(i => i.StoreId == storeId)
                .OrderBy(i => i.Quantity)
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
                .Where(i => i.Quantity - i.Quantity /* ReservedQuantity removed */ <= i.LowStockThreshold);

            if (storeId.HasValue)
            {
                query = query.Where(i => i.StoreId == storeId.Value);
            }

            return await query
                .Include(i => i.Store)
                .OrderBy(i => i.Quantity - i.Quantity /* ReservedQuantity removed */)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<StoreInventory>> GetByVariantIdsWithStoreAsync(IEnumerable<Guid> variantIds)
        {
            return await _context.Inventories
                .Include(i => i.Store)
                .Where(i => variantIds.Contains(i.ProductVariantId) && i.Quantity - i.Quantity /* ReservedQuantity removed */ > 0)
                .ToListAsync();
        }
    }
}
