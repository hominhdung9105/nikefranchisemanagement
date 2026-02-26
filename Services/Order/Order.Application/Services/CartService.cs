using Order.Application.Dtos.Cart;
using Order.Application.Interface.Repositories;
using Order.Application.Interface.Services;
using Order.Domain.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Order.Application.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;

        public CartService(ICartRepository cartRepository, ICartItemRepository cartItemRepository)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
        }

        public async Task<CartDto> GetCartByCustomerIdAsync(Guid customerId)
        {
            var cart = await _cartRepository.GetCartWithItemsAsync(customerId);
            
            if (cart == null)
            {
                cart = new Cart { CustomerId = customerId };
                await _cartRepository.AddAsync(cart);
            }

            return MapToDto(cart);
        }

        public async Task<CartDto> AddToCartAsync(Guid customerId, AddToCartRequest request)
        {
            var cart = await _cartRepository.GetCartWithItemsAsync(customerId);
            
            if (cart == null)
            {
                cart = new Cart { CustomerId = customerId };
                await _cartRepository.AddAsync(cart);
            }

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductVariantId == request.ProductVariantId);

            if (existingItem != null)
            {
                existingItem.Quantity += request.Quantity;
                existingItem.UpdatedAt = DateTime.UtcNow;
                await _cartItemRepository.UpdateAsync(existingItem);
            }
            else
            {
                var newItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductVariantId = request.ProductVariantId,
                    Quantity = request.Quantity
                };
                await _cartItemRepository.AddAsync(newItem);
                cart.CartItems.Add(newItem);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _cartRepository.UpdateAsync(cart);

            return MapToDto(cart);
        }

        public async Task<CartDto> UpdateCartItemQuantityAsync(Guid customerId, Guid cartItemId, UpdateCartItemRequest request)
        {
            var cart = await _cartRepository.GetCartWithItemsAsync(customerId);
            if (cart == null)
                throw new Exception("Cart not found.");

            var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item == null)
                throw new Exception("Cart item not found in this cart.");

            item.Quantity = request.Quantity;
            item.UpdatedAt = DateTime.UtcNow;
            await _cartItemRepository.UpdateAsync(item);

            cart.UpdatedAt = DateTime.UtcNow;
            await _cartRepository.UpdateAsync(cart);

            return MapToDto(cart);
        }

        public async Task<CartDto> UpdateCartItemVariantAsync(Guid customerId, Guid cartItemId, UpdateCartItemVariantRequest request)
        {
            var cart = await _cartRepository.GetCartWithItemsAsync(customerId);
            if (cart == null)
                throw new Exception("Cart not found.");

            var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item == null)
                throw new Exception("Cart item not found in this cart.");

            if (item.ProductVariantId == request.NewProductVariantId)
                return MapToDto(cart); // No change needed

            // Check if the new variant already exists in the cart to merge them
            var existingSameVariantItem = cart.CartItems.FirstOrDefault(ci => ci.Id != cartItemId && ci.ProductVariantId == request.NewProductVariantId);
            if (existingSameVariantItem != null)
            {
                // Merge quantities
                existingSameVariantItem.Quantity += item.Quantity;
                existingSameVariantItem.UpdatedAt = DateTime.UtcNow;
                await _cartItemRepository.UpdateAsync(existingSameVariantItem);
                
                // Remove the old item
                await _cartItemRepository.DeleteAsync(item);
                cart.CartItems.Remove(item);
            }
            else
            {
                // Just update the variant ID
                item.ProductVariantId = request.NewProductVariantId;
                item.UpdatedAt = DateTime.UtcNow;
                await _cartItemRepository.UpdateAsync(item);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _cartRepository.UpdateAsync(cart);

            return MapToDto(cart);
        }

        public async Task RemoveFromCartAsync(Guid customerId, Guid cartItemId)
        {
            var cart = await _cartRepository.GetCartWithItemsAsync(customerId);
            if (cart == null)
                return;

            var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item != null)
            {
                await _cartItemRepository.DeleteAsync(item);
                cart.UpdatedAt = DateTime.UtcNow;
                await _cartRepository.UpdateAsync(cart);
            }
        }

        private CartDto MapToDto(Cart cart)
        {
            return new CartDto
            {
                Id = cart.Id,
                CustomerId = cart.CustomerId,
                Items = cart.CartItems.Select(ci => new CartItemDto
                {
                    Id = ci.Id,
                    CartId = ci.CartId,
                    ProductVariantId = ci.ProductVariantId,
                    Quantity = ci.Quantity
                }).ToList()
            };
        }
    }
}
