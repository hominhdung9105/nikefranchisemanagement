using Order.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Order.Application.Interface.Repositories
{
    public interface IReturnRequestItemRepository
    {
        Task<ReturnRequestItem?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<ReturnRequestItem>> GetAllAsync();
        Task<ReturnRequestItem> AddAsync(ReturnRequestItem entity);
        Task UpdateAsync(ReturnRequestItem entity);
        Task DeleteAsync(ReturnRequestItem entity);
        Task<IReadOnlyList<ReturnRequestItem>> GetItemsByReturnRequestIdAsync(Guid returnRequestId);
    }
}
