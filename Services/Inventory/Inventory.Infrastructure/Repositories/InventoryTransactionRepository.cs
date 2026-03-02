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
    public class InventoryTransactionRepository : IInventoryTransactionRepository
    {
        private readonly InventoryDbContext _context;

        public InventoryTransactionRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<InventoryTransaction?> GetByIdAsync(Guid id)
        {
            return await _context.InventoryTransactions.FindAsync(id);
        }

        public async Task<IReadOnlyList<InventoryTransaction>> GetAllAsync()
        {
            return await _context.InventoryTransactions.ToListAsync();
        }

        public async Task<InventoryTransaction> AddAsync(InventoryTransaction entity)
        {
            await _context.InventoryTransactions.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(InventoryTransaction entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(InventoryTransaction entity)
        {
            _context.InventoryTransactions.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<InventoryTransaction>> GetTransactionsByStoreIdAsync(Guid storeId)
        {
            return await _context.InventoryTransactions
                .Where(t => t.StoreId == storeId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<InventoryTransaction>> GetTransactionsByProductVariantIdAsync(Guid productVariantId)
        {
            return await _context.InventoryTransactions
                .Where(t => t.ProductVariantId == productVariantId)
                .Include(t => t.Store)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<InventoryTransaction>> GetTransactionsByTypeAsync(InventoryTransactionType type)
        {
            return await _context.InventoryTransactions
                .Where(t => t.TransactionType == type)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<InventoryTransaction>> GetTransactionsByReferenceAsync(string referenceType, Guid referenceId)
        {
            return await _context.InventoryTransactions
                .Where(t => t.ReferenceType == referenceType && t.ReferenceId == referenceId)
                .OrderBy(t => t.CreatedAt)
                .ToListAsync();
        }
    }
}
