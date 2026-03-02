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
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProductVariantClient _productVariantClient;

        public CartService(IUnitOfWork unitOfWork, IProductVariantClient productVariantClient)
        {
            _unitOfWork = unitOfWork;
            _productVariantClient = productVariantClient;
        }

        public async Task<CartDto> GetCartByCustomerIdAsync(Guid customerId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(customerId);

            if (cart == null)
            {
                cart = new Cart { CustomerId = customerId };
                await _unitOfWork.Carts.AddAsync(cart);
                await _unitOfWork.SaveChangesAsync();
            }

            return MapToDto(cart);
        }

        public async Task<CartDto> AddToCartAsync(Guid customerId, AddToCartRequest request)
        {
            // Fetch ProductVariant from Product Service for snapshot data
            var variantData = await _productVariantClient.GetProductVariantByIdAsync(request.ProductVariantId);
            if (variantData == null)
            {
                throw new InvalidOperationException($"Product variant {request.ProductVariantId} not found");
            }

            if (!variantData.IsActive)
            {
                throw new InvalidOperationException($"Product variant {request.ProductVariantId} is not active");
            }

            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(customerId);

            if (cart == null)
            {
                cart = new Cart { CustomerId = customerId };
                await _unitOfWork.Carts.AddAsync(cart);
                await _unitOfWork.SaveChangesAsync();
            }

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductVariantId == request.ProductVariantId);

            if (existingItem != null)
            {
                existingItem.Quantity += request.Quantity;
                existingItem.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.CartItems.UpdateAsync(existingItem);
            }
            else
            {
                var newItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductVariantId = request.ProductVariantId,
                    Quantity = request.Quantity,
                    // Snapshot data from Product Service
                    ProductId = variantData.ProductId,
                    ProductName = variantData.ProductName,
                    SKU = variantData.Sku,
                    Size = variantData.Size,
                    Color = variantData.Color,
                    Price = variantData.CurrentPrice,
                    StoreId = request.StoreId
                };
                await _unitOfWork.CartItems.AddAsync(newItem);
                cart.CartItems.Add(newItem);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Carts.UpdateAsync(cart);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(cart);
        }

        public async Task<CartDto> UpdateCartItemQuantityAsync(Guid customerId, Guid cartItemId, UpdateCartItemRequest request)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(customerId);
            if (cart == null)
                throw new InvalidOperationException("Cart not found.");

            var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item == null)
                throw new InvalidOperationException("Cart item not found in this cart.");

            item.Quantity = request.Quantity;
            item.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.CartItems.UpdateAsync(item);

            cart.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Carts.UpdateAsync(cart);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(cart);
        }

        public async Task<CartDto> UpdateCartItemVariantAsync(Guid customerId, Guid cartItemId, UpdateCartItemVariantRequest request)
        {
            // Fetch new variant data for snapshot
            var variantData = await _productVariantClient.GetProductVariantByIdAsync(request.NewProductVariantId);
            if (variantData == null)
            {
                throw new InvalidOperationException($"Product variant {request.NewProductVariantId} not found");
            }

            if (!variantData.IsActive)
            {
                throw new InvalidOperationException($"Product variant {request.NewProductVariantId} is not active");
            }

            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(customerId);
            if (cart == null)
                throw new InvalidOperationException("Cart not found.");

            var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item == null)
                throw new InvalidOperationException("Cart item not found in this cart.");

            if (item.ProductVariantId == request.NewProductVariantId)
                return MapToDto(cart);

            var existingSameVariantItem = cart.CartItems.FirstOrDefault(ci => ci.Id != cartItemId && ci.ProductVariantId == request.NewProductVariantId);
            if (existingSameVariantItem != null)
            {
                existingSameVariantItem.Quantity += item.Quantity;
                existingSameVariantItem.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.CartItems.UpdateAsync(existingSameVariantItem);

                await _unitOfWork.CartItems.DeleteAsync(item);
                cart.CartItems.Remove(item);
            }
            else
            {
                // Update with new variant snapshot data
                item.ProductVariantId = request.NewProductVariantId;
                item.ProductId = variantData.ProductId;
                item.ProductName = variantData.ProductName;
                item.SKU = variantData.Sku;
                item.Size = variantData.Size;
                item.Color = variantData.Color;
                item.Price = variantData.CurrentPrice;
                item.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.CartItems.UpdateAsync(item);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Carts.UpdateAsync(cart);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(cart);
        }

        public async Task RemoveFromCartAsync(Guid customerId, Guid cartItemId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(customerId);
            if (cart == null)
                return;

            var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item != null)
            {
                await _unitOfWork.CartItems.DeleteAsync(item);
                cart.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.Carts.UpdateAsync(cart);
                await _unitOfWork.SaveChangesAsync();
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
                    Quantity = ci.Quantity,
                    // Include snapshot data in response
                    ProductId = ci.ProductId,
                    ProductName = ci.ProductName,
                    SKU = ci.SKU,
                    Size = ci.Size,
                    Color = ci.Color,
                    Price = ci.Price,
                    StoreId = ci.StoreId
                }).ToList()
            };
        }
    }
}
