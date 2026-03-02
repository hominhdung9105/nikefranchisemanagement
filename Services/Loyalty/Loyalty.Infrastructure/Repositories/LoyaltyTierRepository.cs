using Microsoft.EntityFrameworkCore;
using Loyalty.Application.Interface.Repositories;
using Loyalty.Domain.Entities;
using Loyalty.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Loyalty.Infrastructure.Repositories
{
    public class LoyaltyTierRepository : ILoyaltyTierRepository
    {
        private readonly LoyaltyDbContext _context;

        public LoyaltyTierRepository(LoyaltyDbContext context)
        {
            _context = context;
        }

        public async Task<LoyaltyTier?> GetByIdAsync(Guid id)
        {
            return await _context.LoyaltyTiers.FindAsync(id);
        }

        public async Task<IReadOnlyList<LoyaltyTier>> GetAllAsync()
        {
            return await _context.LoyaltyTiers.ToListAsync();
        }

        public async Task<LoyaltyTier> AddAsync(LoyaltyTier entity)
        {
            await _context.LoyaltyTiers.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(LoyaltyTier entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(LoyaltyTier entity)
        {
            _context.LoyaltyTiers.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<LoyaltyTier>> GetActiveTiersAsync()
        {
            return await _context.LoyaltyTiers
                .Where(t => t.IsActive)
                .OrderBy(t => t.SortOrder)
                .ToListAsync();
        }

        public async Task<LoyaltyTier?> GetTierByMinSpendingAsync(decimal totalSpent)
        {
            return await _context.LoyaltyTiers
                .Where(t => t.IsActive && t.MinSpending <= totalSpent)
                .OrderByDescending(t => t.MinSpending)
                .FirstOrDefaultAsync();
        }
    }
}
