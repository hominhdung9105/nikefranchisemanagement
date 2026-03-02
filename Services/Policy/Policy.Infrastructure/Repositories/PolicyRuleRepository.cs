using Microsoft.EntityFrameworkCore;
using Policy.Application.Interface.Repositories;
using Policy.Domain.Entities;
using Policy.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Policy.Infrastructure.Repositories
{
    public class PolicyRuleRepository : IPolicyRuleRepository
    {
        private readonly PolicyDbContext _context;

        public PolicyRuleRepository(PolicyDbContext context)
        {
            _context = context;
        }

        public async Task<PolicyRule?> GetByIdAsync(Guid id)
        {
            return await _context.PolicyRules.FindAsync(id);
        }

        public async Task<IReadOnlyList<PolicyRule>> GetAllAsync()
        {
            return await _context.PolicyRules.ToListAsync();
        }

        public async Task<PolicyRule> AddAsync(PolicyRule entity)
        {
            await _context.PolicyRules.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(PolicyRule entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(PolicyRule entity)
        {
            _context.PolicyRules.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<PolicyRule?> GetRuleByKeyAsync(Guid policyId, string ruleKey)
        {
            return await _context.PolicyRules
                .FirstOrDefaultAsync(r => r.PolicyId == policyId && r.RuleKey == ruleKey);
        }

        public async Task<IReadOnlyList<PolicyRule>> GetRulesByPolicyIdAsync(Guid policyId)
        {
            return await _context.PolicyRules
                .Where(r => r.PolicyId == policyId)
                .OrderBy(r => r.RuleKey)
                .ToListAsync();
        }
    }
}
