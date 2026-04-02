using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Domain.Enums;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace PurchaseOrder.API.Controllers.System;

[ApiController]
[Route("api/purchase-orders/statuses")]
public class PurchaseOrderStatusesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetStatuses()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<PurchaseOrderStatus>(status => status switch
            {
                PurchaseOrderStatus.PendingFranchiseeApproval => "Pending Franchisee Approval",
                PurchaseOrderStatus.CancelledByFranchisee => "Cancelled by Franchisee",
                _ => status.ToString()
            })));
}
