using Microsoft.EntityFrameworkCore;
using Order.Application.Interface.Repositories;
using Order.Domain.Entities;
using Order.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Order.Infrastructure.Repositories
{
    public class OrderStatusHistoryRepository : IOrderStatusHistoryRepository
    {
        private readonly OrderDbContext _context;

        public OrderStatusHistoryRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<OrderStatusHistory?> GetByIdAsync(Guid id)
        {
            return await _context.OrderStatusHistories.FindAsync(id);
        }

        public async Task<IReadOnlyList<OrderStatusHistory>> GetAllAsync()
        {
            return await _context.OrderStatusHistories.ToListAsync();
        }

        public async Task<OrderStatusHistory> AddAsync(OrderStatusHistory entity)
        {
            await _context.OrderStatusHistories.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(OrderStatusHistory entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(OrderStatusHistory entity)
        {
            _context.OrderStatusHistories.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<OrderStatusHistory>> GetHistoriesByOrderIdAsync(Guid orderId)
        {
            return await _context.OrderStatusHistories
                .Where(h => h.OrderId == orderId)
                .OrderBy(h => h.ChangedAt)
                .ToListAsync();
        }
    }
}
