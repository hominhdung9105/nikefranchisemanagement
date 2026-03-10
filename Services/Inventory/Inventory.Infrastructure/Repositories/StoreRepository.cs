using Microsoft.EntityFrameworkCore;
using Inventory.Application.Interface.Repositories;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Inventory.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Inventory.Infrastructure.Repositories
{
    public class StoreRepository : IStoreRepository
    {
        private readonly InventoryDbContext _context;

        public StoreRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<Store?> GetByIdAsync(Guid id)
        {
            return await _context.Stores.FindAsync(id);
        }

        public async Task<IReadOnlyList<Store>> GetAllAsync()
        {
            return await _context.Stores.ToListAsync();
        }

        public async Task<Store> AddAsync(Store entity)
        {
            await _context.Stores.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(Store entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Store entity)
        {
            _context.Stores.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<Store>> GetActiveStoresAsync()
        {
            return await _context.Stores
                .Where(s => s.Status == StoreStatus.Operational)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Store?> GetStoreWithInventoriesAsync(Guid id)
        {
            return await _context.Stores
                .Include(s => s.Inventories)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Stores
                .AnyAsync(s => s.Name == name);
        }

        public async Task<bool> ExistsByContractIdAsync(Guid contractId)
        {
            return await _context.Stores
                .AnyAsync(s => s.ContractId == contractId);
        }

        public async Task<IReadOnlyList<Store>> GetByFranchiseeIdAsync(Guid franchiseeId)
        {
            return await _context.Stores
                .Where(s => s.FranchiseeId == franchiseeId)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<int> CountOperationalByFranchiseeAsync(Guid franchiseeId)
        {
            return await _context.Stores
                .CountAsync(s => s.FranchiseeId == franchiseeId && s.Status == StoreStatus.Operational);
        }

        public async Task<bool> ValidateStoreOwnershipAsync(Guid storeId, Guid franchiseeId)
        {
            return await _context.Stores
                .AnyAsync(s => s.Id == storeId && s.FranchiseeId == franchiseeId);
        }

        public async Task<Store?> GetStoreWithStatusAsync(Guid storeId)
        {
            return await _context.Stores
                .FirstOrDefaultAsync(s => s.Id == storeId);
        }
    }
}
