using Microsoft.EntityFrameworkCore;
using Order.Application.Interface.Repositories;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Order.Infrastructure.Repositories
{
    public class ReturnRequestRepository : IReturnRequestRepository
    {
        private readonly OrderDbContext _context;

        public ReturnRequestRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<ReturnRequest?> GetByIdAsync(Guid id)
        {
            return await _context.ReturnRequests.FindAsync(id);
        }

        public async Task<IReadOnlyList<ReturnRequest>> GetAllAsync()
        {
            return await _context.ReturnRequests.ToListAsync();
        }

        public async Task<ReturnRequest> AddAsync(ReturnRequest entity)
        {
            await _context.ReturnRequests.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(ReturnRequest entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(ReturnRequest entity)
        {
            _context.ReturnRequests.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<ReturnRequest?> GetReturnRequestWithItemsAsync(Guid id)
        {
            return await _context.ReturnRequests
                .Include(r => r.ReturnRequestItems)
                    .ThenInclude(i => i.OrderItem)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IReadOnlyList<ReturnRequest>> GetReturnRequestsByOrderIdAsync(Guid orderId)
        {
            return await _context.ReturnRequests
                .Where(r => r.OrderId == orderId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<ReturnRequest>> GetReturnRequestsByCustomerIdAsync(Guid customerId)
        {
            return await _context.ReturnRequests
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<ReturnRequest>> GetReturnRequestsByStatusAsync(ReturnRequestStatus status)
        {
            return await _context.ReturnRequests
                .Where(r => r.Status == status)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}
