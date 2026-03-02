using Policy.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Policy.Application.Interface.Repositories
{
    public interface IPolicyRuleRepository
    {
        Task<PolicyRule?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<PolicyRule>> GetAllAsync();
        Task<PolicyRule> AddAsync(PolicyRule entity);
        Task UpdateAsync(PolicyRule entity);
        Task DeleteAsync(PolicyRule entity);
        Task<IReadOnlyList<PolicyRule>> GetRulesByPolicyIdAsync(Guid policyId);
        Task<PolicyRule?> GetRuleByKeyAsync(Guid policyId, string ruleKey);
    }
}
