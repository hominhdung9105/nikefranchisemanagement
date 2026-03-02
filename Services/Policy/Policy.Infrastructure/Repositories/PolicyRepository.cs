using Microsoft.EntityFrameworkCore;
using Policy.Application.Interface.Repositories;
using Policy.Domain.Enums;
using Policy.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Policy.Infrastructure.Repositories
{
    public class PolicyRepository : IPolicyRepository
    {
        private readonly PolicyDbContext _context;

        public PolicyRepository(PolicyDbContext context)
        {
            _context = context;
        }

        public async Task<Policy.Domain.Entities.Policy?> GetByIdAsync(Guid id)
        {
            return await _context.Policies.FindAsync(id);
        }

        public async Task<IReadOnlyList<Policy.Domain.Entities.Policy>> GetAllAsync()
        {
            return await _context.Policies.ToListAsync();
        }

        public async Task<Policy.Domain.Entities.Policy> AddAsync(Policy.Domain.Entities.Policy entity)
        {
            await _context.Policies.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(Policy.Domain.Entities.Policy entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Policy.Domain.Entities.Policy entity)
        {
            _context.Policies.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<Policy.Domain.Entities.Policy>> GetActivePoliciesAsync()
        {
            return await _context.Policies
                .Where(p => p.IsActive)
                .Include(p => p.Rules)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Policy.Domain.Entities.Policy>> GetPoliciesByTypeAsync(PolicyType type)
        {
            return await _context.Policies
                .Where(p => p.Type == type)
                .Include(p => p.Rules)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Policy.Domain.Entities.Policy?> GetPolicyWithRulesAsync(Guid id)
        {
            return await _context.Policies
                .Include(p => p.Rules)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
