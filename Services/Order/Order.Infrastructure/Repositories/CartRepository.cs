using Microsoft.EntityFrameworkCore;
using Order.Application.Interface.Repositories;
using Order.Domain.Entities;
using Order.Infrastructure.Persistence;
using System;
using System.Threading.Tasks;

namespace Order.Infrastructure.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly OrderDbContext _context;

        public CartRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetByIdAsync(Guid id)
        {
            return await _context.Carts.FindAsync(id);
        }

        public async Task<Cart?> GetByCustomerIdAsync(Guid customerId)
        {
            return await _context.Carts
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }

        public async Task<Cart> AddAsync(Cart entity)
        {
            await _context.Carts.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(Cart entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Cart entity)
        {
            _context.Carts.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<Cart?> GetCartWithItemsAsync(Guid customerId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }
    }
}
