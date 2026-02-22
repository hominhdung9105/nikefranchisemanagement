using Order.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Order.Application.Interface.Repositories
{
    public interface IOrderStatusHistoryRepository
    {
        Task<OrderStatusHistory?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<OrderStatusHistory>> GetAllAsync();
        Task<OrderStatusHistory> AddAsync(OrderStatusHistory entity);
        Task UpdateAsync(OrderStatusHistory entity);
        Task DeleteAsync(OrderStatusHistory entity);
        Task<IReadOnlyList<OrderStatusHistory>> GetHistoriesByOrderIdAsync(Guid orderId);
    }
}
