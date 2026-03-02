using Loyalty.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Loyalty.Application.Interface.Repositories
{
    public interface ILoyaltyTierRepository
    {
        Task<LoyaltyTier?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<LoyaltyTier>> GetAllAsync();
        Task<LoyaltyTier> AddAsync(LoyaltyTier entity);
        Task UpdateAsync(LoyaltyTier entity);
        Task DeleteAsync(LoyaltyTier entity);
        Task<IReadOnlyList<LoyaltyTier>> GetActiveTiersAsync();
        Task<LoyaltyTier?> GetTierByMinSpendingAsync(decimal totalSpent);
    }
}
