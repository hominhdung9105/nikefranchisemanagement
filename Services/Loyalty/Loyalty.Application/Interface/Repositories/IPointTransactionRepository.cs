using Loyalty.Domain.Entities;
using Loyalty.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Loyalty.Application.Interface.Repositories
{
    public interface IPointTransactionRepository
    {
        Task<PointTransaction?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<PointTransaction>> GetAllAsync();
        Task<PointTransaction> AddAsync(PointTransaction entity);
        Task UpdateAsync(PointTransaction entity);
        Task DeleteAsync(PointTransaction entity);
        Task<IReadOnlyList<PointTransaction>> GetTransactionsByAccountIdAsync(Guid accountId);
        Task<IReadOnlyList<PointTransaction>> GetTransactionsByOrderIdAsync(Guid orderId);
        Task<IReadOnlyList<PointTransaction>> GetTransactionsByTypeAsync(PointTransactionType type);
    }
}
