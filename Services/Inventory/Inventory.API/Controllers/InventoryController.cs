using Inventory.Application.DTOs;
using Inventory.Application.Interface.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    /// <summary>
    /// L?y toàn b? t?n kho c?a m?t store (Staff, Manager, Admin)
    /// </summary>
    [HttpGet("store/{storeId}")]
    [Authorize(Roles = "Staff,Manager,Admin")]
    public async Task<IActionResult> GetStoreInventory(Guid storeId)
    {
        var result = await _inventoryService.GetStoreInventoryAsync(storeId);
        return Ok(result);
    }

    /// <summary>
    /// Tìm ki?m và l?c inventory v?i paging (Staff, Manager, Admin)
    /// </summary>
    [HttpGet("search")]
    [Authorize(Roles = "Staff,Manager,Admin")]
    public async Task<IActionResult> SearchInventory([FromQuery] InventorySearchRequest request)
    {
        var result = await _inventoryService.SearchInventoryAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// L?y chi ti?t t?n kho c?a m?t SKU (Staff, Manager, Admin)
    /// </summary>
    [HttpGet("store/{storeId}/variant/{variantId}")]
    [Authorize(Roles = "Staff,Manager,Admin")]
    public async Task<IActionResult> GetInventoryByVariant(Guid storeId, Guid variantId)
    {
        var result = await _inventoryService.GetInventoryByVariantAsync(storeId, variantId);

        if (result == null)
            return NotFound(new { message = "Inventory not found" });

        return Ok(result);
    }

    /// <summary>
    /// C?p nh?t t?n kho th? công (Staff, Manager)
    /// </summary>
    [HttpPut("store/{storeId}/variant/{variantId}")]
    [Authorize(Roles = "Staff,Manager")]
    public async Task<IActionResult> UpdateInventory(
        Guid storeId, 
        Guid variantId, 
        [FromBody] UpdateStockRequest request)
    {
        var userId = GetUserIdFromToken();
        if (userId == Guid.Empty)
            return Unauthorized(new { message = "Invalid or missing user ID in token" });
        
        var result = await _inventoryService.UpdateInventoryAsync(storeId, variantId, request, userId);
        
        if (!result.Success)
            return BadRequest(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Ki?m tra t?n kho available (Public - cho Order Service, không c?n auth)
    /// </summary>
    [HttpPost("check")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckAvailability([FromBody] CheckAvailabilityRequest request)
    {
        var result = await _inventoryService.CheckAvailabilityAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// Get stores that have stock for given variant IDs (Public - for Product Service)
    /// </summary>
    [HttpPost("variants/stores")]
    [AllowAnonymous]
    public async Task<IActionResult> GetStoresByVariantIds([FromBody] List<Guid> variantIds)
    {
        var result = await _inventoryService.GetStoresByVariantIdsAsync(variantIds);
        return Ok(result);
    }

    /// <summary>
    /// Reserve t?n kho khi t?o Order (Internal API - API Key ho?c Service Auth)
    /// </summary>
    [HttpPost("reserve")]
    [Authorize]
    public async Task<IActionResult> ReserveStock([FromBody] ReserveStockRequest request)
    {
        var userId = GetUserIdFromToken();
        if (userId == Guid.Empty)
        {
            // Fallback: N?u Order Service g?i mà không có JWT, dùng system user
            userId = Guid.Parse("00000000-0000-0000-0000-000000000001"); // System Admin
        }
        
        var result = await _inventoryService.ReserveStockAsync(request, userId);
        
        if (!result.Success)
            return BadRequest(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Release t?n kho khi h?y Order (Internal API)
    /// </summary>
    [HttpPost("release")]
    [Authorize]
    public async Task<IActionResult> ReleaseStock([FromBody] ReleaseStockRequest request)
    {
        var userId = GetUserIdFromToken();
        if (userId == Guid.Empty)
        {
            userId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        }
        
        var result = await _inventoryService.ReleaseStockAsync(request, userId);
        
        if (!result.Success)
            return BadRequest(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Confirm xu?t kho khi Order hoàn thành (Internal API)
    /// </summary>
    [HttpPost("confirm-export")]
    [Authorize]
    public async Task<IActionResult> ConfirmExport([FromBody] ConfirmExportRequest request)
    {
        var userId = GetUserIdFromToken();
        if (userId == Guid.Empty)
        {
            userId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        }
        
        var result = await _inventoryService.ConfirmExportAsync(request, userId);
        
        if (!result.Success)
            return BadRequest(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Extract UserId t? JWT token claims
    /// </summary>
    private Guid GetUserIdFromToken()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                       ?? User.FindFirst("sub")?.Value 
                       ?? User.FindFirst("userId")?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim))
            return Guid.Empty;
        
        return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
    }
}
