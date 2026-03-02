using Microsoft.EntityFrameworkCore;
using Order.Application.Interface.Repositories;
using Order.Domain.Entities;
using Order.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Order.Infrastructure.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly OrderDbContext _context;

        public OrderItemRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<OrderItem?> GetByIdAsync(Guid id)
        {
            return await _context.OrderItems.FindAsync(id);
        }

        public async Task<IReadOnlyList<OrderItem>> GetAllAsync()
        {
            return await _context.OrderItems.ToListAsync();
        }

        public async Task<OrderItem> AddAsync(OrderItem entity)
        {
            await _context.OrderItems.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(OrderItem entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(OrderItem entity)
        {
            _context.OrderItems.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<OrderItem>> GetItemsByOrderIdAsync(Guid orderId)
        {
            return await _context.OrderItems
                .Where(i => i.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<OrderItem>> GetItemsByProductVariantIdAsync(Guid productVariantId)
        {
            return await _context.OrderItems
                .Where(i => i.ProductVariantId == productVariantId)
                .Include(i => i.Order)
                .ToListAsync();
        }
    }
}
