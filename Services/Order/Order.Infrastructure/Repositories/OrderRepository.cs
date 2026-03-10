using Microsoft.EntityFrameworkCore;
using Order.Application.Interface.Repositories;
using Order.Domain.Enums;
using Order.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Order.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _context;

        public OrderRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<Order.Domain.Entities.Order?> GetByIdAsync(Guid id)
        {
            return await _context.Orders.FindAsync(id);
        }

        public async Task<IReadOnlyList<Order.Domain.Entities.Order>> GetAllAsync()
        {
            return await _context.Orders.ToListAsync();
        }

        public async Task<Order.Domain.Entities.Order> AddAsync(Order.Domain.Entities.Order entity)
        {
            await _context.Orders.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(Order.Domain.Entities.Order entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Order.Domain.Entities.Order entity)
        {
            _context.Orders.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<Order.Domain.Entities.Order?> GetByCodeAsync(string code)
        {
            return await _context.Orders
                .FirstOrDefaultAsync(o => o.Code == code);
        }

        public async Task<Order.Domain.Entities.Order?> GetOrderWithDetailsAsync(Guid id)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IReadOnlyList<Order.Domain.Entities.Order>> GetOrdersByStoreIdAsync(Guid storeId)
        {
            return await _context.Orders
                .Where(o => o.StoreId == storeId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Order.Domain.Entities.Order>> GetOrdersByStatusAsync(OrderStatus status)
        {
            return await _context.Orders
                .Where(o => o.Status == status)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ExistsByCodeAsync(string code)
        {
            return await _context.Orders.AnyAsync(o => o.Code == code);
        }

        public async Task<decimal> GetFranchiseeRevenueAsync(Guid franchiseeId, DateTime startDate, DateTime endDate)
        {
            return await _context.Orders
                .Where(o => o.FranchiseeId == franchiseeId 
                    && o.CreatedAt >= startDate 
                    && o.CreatedAt < endDate)
                .SumAsync(o => o.TotalAmount);
        }

        public async Task<Dictionary<string, decimal>> GetMonthlyRevenueBreakdownAsync(Guid franchiseeId, int monthsBack)
        {
            var startDate = DateTime.UtcNow.AddMonths(-monthsBack);
            var orders = await _context.Orders
                .Where(o => o.FranchiseeId == franchiseeId && o.CreatedAt >= startDate)
                .ToListAsync();

            return orders
                .GroupBy(o => o.CreatedAt.ToString("yyyy-MM"))
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(o => o.TotalAmount)
                );
        }
    }
}
