using Microsoft.EntityFrameworkCore;
using SupplyRequest.Application.Interface.Repositories;
using SupplyRequest.Domain.Entities;
using SupplyRequest.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SupplyRequest.Infrastructure.Repositories
{
    public class SupplyRequestItemRepository : ISupplyRequestItemRepository
    {
        private readonly SupplyRequestDbContext _context;

        public SupplyRequestItemRepository(SupplyRequestDbContext context)
        {
            _context = context;
        }

        public async Task<SupplyRequestItem?> GetByIdAsync(Guid id)
        {
            return await _context.SupplyRequestItems.FindAsync(id);
        }

        public async Task<IReadOnlyList<SupplyRequestItem>> GetAllAsync()
        {
            return await _context.SupplyRequestItems.ToListAsync();
        }

        public async Task<SupplyRequestItem> AddAsync(SupplyRequestItem entity)
        {
            await _context.SupplyRequestItems.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(SupplyRequestItem entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(SupplyRequestItem entity)
        {
            _context.SupplyRequestItems.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<SupplyRequestItem>> GetItemsByRequestIdAsync(Guid requestId)
        {
            return await _context.SupplyRequestItems
                .Where(i => i.RequestId == requestId)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<SupplyRequestItem>> GetItemsByProductVariantIdAsync(Guid productVariantId)
        {
            return await _context.SupplyRequestItems
                .Where(i => i.ProductVariantId == productVariantId)
                .Include(i => i.Request)
                .ToListAsync();
        }
    }
}
