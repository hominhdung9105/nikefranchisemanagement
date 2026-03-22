using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.DTOs;
using PurchaseOrder.Application.Interface.Services;

namespace PurchaseOrder.API.Controllers.Internal;

[ApiController]
[Route("api/internal/purchase-orders")]
public class InternalPurchaseOrdersController : ControllerBase
{
    private readonly IPurchaseOrderService _purchaseOrderService;

    public InternalPurchaseOrdersController(IPurchaseOrderService purchaseOrderService)
    {
        _purchaseOrderService = purchaseOrderService;
    }

    [HttpGet("franchisee/{franchiseeId:guid}")]
    public async Task<IActionResult> GetByFranchisee(Guid franchiseeId, [FromQuery] AdminPOFilter filter)
        => Ok(await _purchaseOrderService.GetByFranchiseeAsync(franchiseeId, filter));

    [HttpGet("franchisee/{franchiseeId:guid}/count")]
    public async Task<IActionResult> GetCountByFranchisee(Guid franchiseeId, [FromQuery] AdminPOFilter filter)
    {
        var result = await _purchaseOrderService.GetByFranchiseeAsync(franchiseeId, filter);
        return Ok(new { result.TotalCount });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var po = await _purchaseOrderService.GetByIdAsync(id);
        return po == null ? NotFound() : Ok(po);
    }
}
