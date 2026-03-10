using Inventory.Application.DTOs;
using Inventory.Application.Interface.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet("store/{storeId:guid}")]
        public async Task<IActionResult> GetStoreInventory(Guid storeId)
        {
            var result = await _inventoryService.GetStoreInventoryAsync(storeId);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchInventory([FromQuery] InventorySearchRequest request)
        {
            var result = await _inventoryService.SearchInventoryAsync(request);
            return Ok(result);
        }

        [HttpGet("store/{storeId:guid}/variant/{productVariantId:guid}")]
        public async Task<IActionResult> GetInventoryByVariant(Guid storeId, Guid productVariantId)
        {
            var result = await _inventoryService.GetInventoryByVariantAsync(storeId, productVariantId);
            return result is null ? NotFound() : Ok(result);
        }

        [Authorize]
        [HttpPut("store/{storeId:guid}/variant/{productVariantId:guid}")]
        public async Task<IActionResult> UpdateInventory(
            Guid storeId,
            Guid productVariantId,
            [FromBody] UpdateStockRequest request)
        {
            var userId = GetCurrentUserId();
            var result = await _inventoryService.UpdateInventoryAsync(storeId, productVariantId, request, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("stores/{storeId:guid}/deduct-stock")]
        public async Task<IActionResult> DeductStock(Guid storeId, [FromBody] DeductStockRequest request)
        {
            var userId = GetCurrentUserId();
            var result = await _inventoryService.DeductStockAsync(storeId, request, userId);
            if (result.Success)
            {
                return Ok(result);
            }

            return MapErrorResult(result);
        }

        [HttpPost("stores/{storeId:guid}/add-stock")]
        public async Task<IActionResult> AddStock(Guid storeId, [FromBody] AddStockRequest request)
        {
            var userId = GetCurrentUserId();
            var result = await _inventoryService.AddStockAsync(storeId, request, userId);
            if (result.Success)
            {
                return Ok(result);
            }

            return MapErrorResult(result);
        }

        [HttpGet("stores/{storeId:guid}/low-stock")]
        public async Task<IActionResult> GetLowStockProducts(Guid storeId)
        {
            var result = await _inventoryService.GetLowStockProductsAsync(storeId);
            return Ok(result);
        }

        [HttpPost("check-availability")]
        public async Task<IActionResult> CheckAvailability([FromBody] CheckAvailabilityRequest request)
        {
            var result = await _inventoryService.CheckAvailabilityAsync(request);
            return Ok(result);
        }

        [HttpPost("stores-by-variants")]
        public async Task<IActionResult> GetStoresByVariantIds([FromBody] IEnumerable<Guid> variantIds)
        {
            var result = await _inventoryService.GetStoresByVariantIdsAsync(variantIds);
            return Ok(result);
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("userId")?.Value
                ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                return Guid.Empty;

            return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
        }

        private IActionResult MapErrorResult(OperationResult result)
        {
            if (result.Data != null && result.Data.TryGetValue("errorCode", out var errorCodeObj))
            {
                var errorCode = errorCodeObj?.ToString();
                if (string.Equals(errorCode, "VERSION_CONFLICT", StringComparison.OrdinalIgnoreCase))
                    return Conflict(result);

                if (string.Equals(errorCode, "NOT_FOUND", StringComparison.OrdinalIgnoreCase))
                    return NotFound(result);
            }

            return BadRequest(result);
        }
    }
}