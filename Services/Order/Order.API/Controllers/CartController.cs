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

        // Ideally, CustomerId comes from User context (Claims), but taking from route for simplicity if not set up
        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCart(Guid customerId)
        {
            var cart = await _cartService.GetCartByCustomerIdAsync(customerId);
            return Ok(cart);
        }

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
