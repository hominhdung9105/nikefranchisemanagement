using Microsoft.EntityFrameworkCore;
using Order.Application.Interface.Repositories;
using Order.Domain.Entities;
using Order.Infrastructure.Persistence;
using System;
using System.Threading.Tasks;

namespace Order.Infrastructure.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly OrderDbContext _context;

        public CartItemRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<CartItem?> GetByIdAsync(Guid id)
        {
            return await _context.CartItems.FindAsync(id);
        }

        public async Task<CartItem> AddAsync(CartItem entity)
        {
            await _context.CartItems.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(CartItem entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(CartItem entity)
        {
            _context.CartItems.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<CartItem?> GetCustomCartItemAsync(Guid cartId, Guid productVariantId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductVariantId == productVariantId);
        }
    }
}
