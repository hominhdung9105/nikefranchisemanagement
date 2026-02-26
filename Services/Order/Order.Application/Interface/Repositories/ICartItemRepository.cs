using Order.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Order.Application.Interface.Repositories
{
    public interface ICartItemRepository
    {
        Task<CartItem?> GetByIdAsync(Guid id);
        Task<CartItem> AddAsync(CartItem entity);
        Task UpdateAsync(CartItem entity);
        Task DeleteAsync(CartItem entity);
        Task<CartItem?> GetCustomCartItemAsync(Guid cartId, Guid productVariantId);
    }
}
