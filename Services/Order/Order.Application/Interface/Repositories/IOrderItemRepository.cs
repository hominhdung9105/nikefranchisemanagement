using Order.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Order.Application.Interface.Repositories
{
    public interface IOrderItemRepository
    {
        Task<OrderItem?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<OrderItem>> GetAllAsync();
        Task<OrderItem> AddAsync(OrderItem entity);
        Task UpdateAsync(OrderItem entity);
        Task DeleteAsync(OrderItem entity);
        Task<IReadOnlyList<OrderItem>> GetItemsByOrderIdAsync(Guid orderId);
        Task<IReadOnlyList<OrderItem>> GetItemsByProductVariantIdAsync(Guid productVariantId);
    }
}
