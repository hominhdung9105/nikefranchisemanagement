using Loyalty.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Loyalty.Application.Interface.Repositories
{
    public interface ILoyaltyAccountRepository
    {
        Task<LoyaltyAccount?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<LoyaltyAccount>> GetAllAsync();
        Task<LoyaltyAccount> AddAsync(LoyaltyAccount entity);
        Task UpdateAsync(LoyaltyAccount entity);
        Task DeleteAsync(LoyaltyAccount entity);
        Task<LoyaltyAccount?> GetByCustomerIdAsync(Guid customerId);
        Task<LoyaltyAccount?> GetAccountWithTransactionsAsync(Guid id);
        Task<IReadOnlyList<LoyaltyAccount>> GetAccountsByTierIdAsync(Guid tierId);
    }
}
