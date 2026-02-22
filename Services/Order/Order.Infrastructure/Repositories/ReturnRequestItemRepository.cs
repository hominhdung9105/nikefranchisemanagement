using Microsoft.EntityFrameworkCore;
using Order.Application.Interface.Repositories;
using Order.Domain.Entities;
using Order.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Order.Infrastructure.Repositories
{
    public class ReturnRequestItemRepository : IReturnRequestItemRepository
    {
        private readonly OrderDbContext _context;

        public ReturnRequestItemRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<ReturnRequestItem?> GetByIdAsync(Guid id)
        {
            return await _context.ReturnRequestItems.FindAsync(id);
        }

        public async Task<IReadOnlyList<ReturnRequestItem>> GetAllAsync()
        {
            return await _context.ReturnRequestItems.ToListAsync();
        }

        public async Task<ReturnRequestItem> AddAsync(ReturnRequestItem entity)
        {
            await _context.ReturnRequestItems.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(ReturnRequestItem entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(ReturnRequestItem entity)
        {
            _context.ReturnRequestItems.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<ReturnRequestItem>> GetItemsByReturnRequestIdAsync(Guid returnRequestId)
        {
            return await _context.ReturnRequestItems
                .Where(i => i.ReturnRequestId == returnRequestId)
                .Include(i => i.OrderItem)
                .ToListAsync();
        }
    }
}
