using Order.Domain.Entities;
using Order.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Order.Application.Interface.Repositories
{
    public interface IOrderRepository
    {
        Task<Order.Domain.Entities.Order?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Order.Domain.Entities.Order>> GetAllAsync();
        Task<Order.Domain.Entities.Order> AddAsync(Order.Domain.Entities.Order entity);
        Task UpdateAsync(Order.Domain.Entities.Order entity);
        Task DeleteAsync(Order.Domain.Entities.Order entity);
        Task<Order.Domain.Entities.Order?> GetByCodeAsync(string code);
        Task<Order.Domain.Entities.Order?> GetOrderWithDetailsAsync(Guid id);
        Task<IReadOnlyList<Order.Domain.Entities.Order>> GetOrdersByStoreIdAsync(Guid storeId);
        Task<IReadOnlyList<Order.Domain.Entities.Order>> GetOrdersByStatusAsync(OrderStatus status);
        Task<bool> ExistsByCodeAsync(string code);
        Task<decimal> GetFranchiseeRevenueAsync(Guid franchiseeId, DateTime startDate, DateTime endDate);
        Task<Dictionary<string, decimal>> GetMonthlyRevenueBreakdownAsync(Guid franchiseeId, int monthsBack);
    }
}
