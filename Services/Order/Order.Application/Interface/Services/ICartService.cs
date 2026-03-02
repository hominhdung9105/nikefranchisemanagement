using Order.Application.Dtos.Cart;
using System;
using System.Threading.Tasks;

namespace Order.Application.Interface.Services
{
    public interface ICartService
    {
        Task<CartDto> GetCartByCustomerIdAsync(Guid customerId);
        Task<CartDto> AddToCartAsync(Guid customerId, AddToCartRequest request);
        Task<CartDto> UpdateCartItemQuantityAsync(Guid customerId, Guid cartItemId, UpdateCartItemRequest request);
        Task<CartDto> UpdateCartItemVariantAsync(Guid customerId, Guid cartItemId, UpdateCartItemVariantRequest request);
        Task RemoveFromCartAsync(Guid customerId, Guid cartItemId);
    }
}
