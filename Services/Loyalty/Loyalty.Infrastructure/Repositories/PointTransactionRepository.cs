using Microsoft.EntityFrameworkCore;
using Loyalty.Application.Interface.Repositories;
using Loyalty.Domain.Entities;
using Loyalty.Domain.Enums;
using Loyalty.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Loyalty.Infrastructure.Repositories
{
    public class PointTransactionRepository : IPointTransactionRepository
    {
        private readonly LoyaltyDbContext _context;

        public PointTransactionRepository(LoyaltyDbContext context)
        {
            _context = context;
        }

        public async Task<PointTransaction?> GetByIdAsync(Guid id)
        {
            return await _context.PointTransactions.FindAsync(id);
        }

        public async Task<IReadOnlyList<PointTransaction>> GetAllAsync()
        {
            return await _context.PointTransactions.ToListAsync();
        }

        public async Task<PointTransaction> AddAsync(PointTransaction entity)
        {
            await _context.PointTransactions.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(PointTransaction entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(PointTransaction entity)
        {
            _context.PointTransactions.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<PointTransaction>> GetTransactionsByAccountIdAsync(Guid accountId)
        {
            return await _context.PointTransactions
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<PointTransaction>> GetTransactionsByOrderIdAsync(Guid orderId)
        {
            return await _context.PointTransactions
                .Where(t => t.OrderId == orderId)
                .Include(t => t.Account)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<PointTransaction>> GetTransactionsByTypeAsync(PointTransactionType type)
        {
            return await _context.PointTransactions
                .Where(t => t.Type == type)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
    }
}
