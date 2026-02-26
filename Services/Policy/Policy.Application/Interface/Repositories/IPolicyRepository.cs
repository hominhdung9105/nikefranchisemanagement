using Policy.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Policy.Application.Interface.Repositories
{
    public interface IPolicyRepository
    {
        Task<Policy.Domain.Entities.Policy?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Policy.Domain.Entities.Policy>> GetAllAsync();
        Task<Policy.Domain.Entities.Policy> AddAsync(Policy.Domain.Entities.Policy entity);
        Task UpdateAsync(Policy.Domain.Entities.Policy entity);
        Task DeleteAsync(Policy.Domain.Entities.Policy entity);
        Task<IReadOnlyList<Policy.Domain.Entities.Policy>> GetPoliciesByTypeAsync(Domain.Enums.PolicyType type);
        Task<IReadOnlyList<Policy.Domain.Entities.Policy>> GetActivePoliciesAsync();
        Task<Policy.Domain.Entities.Policy?> GetPolicyWithRulesAsync(Guid id);
    }
}
