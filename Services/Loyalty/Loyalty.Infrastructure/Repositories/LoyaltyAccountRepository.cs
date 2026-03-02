using Microsoft.EntityFrameworkCore;
using Loyalty.Application.Interface.Repositories;
using Loyalty.Domain.Entities;
using Loyalty.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Loyalty.Infrastructure.Repositories
{
    public class LoyaltyAccountRepository : ILoyaltyAccountRepository
    {
        private readonly LoyaltyDbContext _context;

        public LoyaltyAccountRepository(LoyaltyDbContext context)
        {
            _context = context;
        }

        public async Task<LoyaltyAccount?> GetByIdAsync(Guid id)
        {
            return await _context.LoyaltyAccounts.FindAsync(id);
        }

        public async Task<IReadOnlyList<LoyaltyAccount>> GetAllAsync()
        {
            return await _context.LoyaltyAccounts.ToListAsync();
        }

        public async Task<LoyaltyAccount> AddAsync(LoyaltyAccount entity)
        {
            await _context.LoyaltyAccounts.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(LoyaltyAccount entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(LoyaltyAccount entity)
        {
            _context.LoyaltyAccounts.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<LoyaltyAccount?> GetByCustomerIdAsync(Guid customerId)
        {
            return await _context.LoyaltyAccounts
                .Include(a => a.Tier)
                .FirstOrDefaultAsync(a => a.CustomerId == customerId);
        }

        public async Task<LoyaltyAccount?> GetAccountWithTransactionsAsync(Guid id)
        {
            return await _context.LoyaltyAccounts
                .Include(a => a.Tier)
                .Include(a => a.PointTransactions.OrderByDescending(t => t.CreatedAt))
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IReadOnlyList<LoyaltyAccount>> GetAccountsByTierIdAsync(Guid tierId)
        {
            return await _context.LoyaltyAccounts
                .Where(a => a.TierId == tierId)
                .Include(a => a.Tier)
                .OrderByDescending(a => a.TotalSpent)
                .ToListAsync();
        }
    }
}
