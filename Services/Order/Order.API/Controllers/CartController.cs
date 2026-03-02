using Microsoft.AspNetCore.Mvc;
using Order.Application.Dtos.Cart;
using Order.Application.Interface.Services;
using System;
using System.Threading.Tasks;

namespace Order.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        /// <summary>
        /// Get customer's cart with total amount
        /// </summary>
        /// <remarks>
        /// Returns cart with:
        /// - List of items (with snapshot data: product name, price, size, color, etc.)
        /// - TotalItems: Total number of items (sum of quantities)
        /// - TotalAmount: Total price of all items in cart
        /// </remarks>
        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCart(Guid customerId)
        {
            var cart = await _cartService.GetCartByCustomerIdAsync(customerId);
            return Ok(cart);
        }

        /// <summary>
        /// Add product variant to cart
        /// </summary>
        /// <remarks>
        /// Adds product to cart with snapshot data from Product Service.
        /// If item already exists, quantity will be added.
        /// 
        /// Response includes:
        /// - Updated cart items with snapshot data
        /// - TotalItems: Total number of items in cart
        /// - TotalAmount: Total price of all items
        /// </remarks>
        [HttpPost("{customerId}/items")]
        public async Task<IActionResult> AddToCart(Guid customerId, [FromBody] AddToCartRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var cart = await _cartService.AddToCartAsync(customerId, request);
            return Ok(cart);
        }

        [HttpPut("{customerId}/items/{cartItemId}/quantity")]
        public async Task<IActionResult> UpdateCartItemQuantity(Guid customerId, Guid cartItemId, [FromBody] UpdateCartItemRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var cart = await _cartService.UpdateCartItemQuantityAsync(customerId, cartItemId, request);
                return Ok(cart);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{customerId}/items/{cartItemId}/variant")]
        public async Task<IActionResult> UpdateCartItemVariant(Guid customerId, Guid cartItemId, [FromBody] UpdateCartItemVariantRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var cart = await _cartService.UpdateCartItemVariantAsync(customerId, cartItemId, request);
                return Ok(cart);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{customerId}/items/{cartItemId}")]
        public async Task<IActionResult> RemoveFromCart(Guid customerId, Guid cartItemId)
        {
            await _cartService.RemoveFromCartAsync(customerId, cartItemId);
            return NoContent();
        }
    }
}
