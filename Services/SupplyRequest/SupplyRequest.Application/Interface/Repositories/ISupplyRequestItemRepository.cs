using SupplyRequest.Domain.Entities;
using System;
using System.Collections.Generic;

namespace SupplyRequest.Application.Interface.Repositories
{
    public interface ISupplyRequestItemRepository
    {
        Task<SupplyRequestItem?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<SupplyRequestItem>> GetAllAsync();
        Task<SupplyRequestItem> AddAsync(SupplyRequestItem entity);
        Task UpdateAsync(SupplyRequestItem entity);
        Task DeleteAsync(SupplyRequestItem entity);
        Task<IReadOnlyList<SupplyRequestItem>> GetItemsByRequestIdAsync(Guid requestId);
        Task<IReadOnlyList<SupplyRequestItem>> GetItemsByProductVariantIdAsync(Guid productVariantId);
    }
}
