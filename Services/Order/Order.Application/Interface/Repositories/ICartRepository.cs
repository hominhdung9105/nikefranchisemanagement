using Order.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Order.Application.Interface.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetByIdAsync(Guid id);
        Task<Cart?> GetByCustomerIdAsync(Guid customerId);
        Task<Cart> AddAsync(Cart entity);
        Task UpdateAsync(Cart entity);
        Task DeleteAsync(Cart entity);
        Task<Cart?> GetCartWithItemsAsync(Guid customerId);
    }
}
