using Inventory.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Inventory.API.Controllers.System;

[ApiController]
[Route("api/inventory/statuses")]
[AllowAnonymous]
public class InventoryStatusesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllStatuses()
        => Ok(ApiResponse<object>.Success(new
        {
            storeStatuses = EnumStatusExtensions.ToStatusOptions<StoreStatus>(),
            inventoryTransactionTypes = EnumStatusExtensions.ToStatusOptions<InventoryTransactionType>()
        }));

    [HttpGet("stores")]
    public IActionResult GetStoreStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<StoreStatus>()));

    [HttpGet("transactions")]
    public IActionResult GetInventoryTransactionTypes()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<InventoryTransactionType>()));
}
