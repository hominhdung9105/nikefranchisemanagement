using Microsoft.AspNetCore.Mvc;
using Order.Application.Interface.Services;

namespace Order.API.Controllers.Internal;

[ApiController]
[Route("api/internal/orders")]
public class InternalOrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public InternalOrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("metrics/{storeId:guid}")]
    public async Task<IActionResult> GetStoreMetrics(Guid storeId)
        => Ok(await _orderService.GetStoreMetricsAsync(storeId));

    [HttpGet("franchisee/{franchiseeId:guid}/revenue")]
    public async Task<IActionResult> GetFranchiseeRevenue(Guid franchiseeId, [FromQuery] string period = "month")
        => Ok(await _orderService.GetFranchiseeRevenueAsync(franchiseeId, period));

    [HttpGet("franchisee/{franchiseeId:guid}/revenue/monthly")]
    public async Task<IActionResult> GetFranchiseeMonthlyRevenue(Guid franchiseeId, [FromQuery] int monthsBack = 6)
        => Ok(await _orderService.GetFranchiseeMonthlyRevenueAsync(franchiseeId, monthsBack));

    [HttpGet("franchisee/{franchiseeId:guid}/revenue/by-store")]
    public async Task<IActionResult> GetFranchiseeRevenueByStore(Guid franchiseeId)
        => Ok(await _orderService.GetFranchiseeRevenueByStoreAsync(franchiseeId));
}
