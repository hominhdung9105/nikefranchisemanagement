using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Payments.Queries;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Payment.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Manager,Franchisee,Staff")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await _mediator.Send(new GetPaymentByIdQuery(id, ResolveRequesterStoreId())));

    [HttpGet("by-order/{orderId:guid}")]
    public async Task<IActionResult> GetByOrderId(Guid orderId)
        => Ok(await _mediator.Send(new GetPaymentByOrderIdQuery(orderId, ResolveRequesterStoreId())));

    private Guid? ResolveRequesterStoreId()
    {
        if (!User.IsInRole("Staff") && !User.IsInRole("Manager"))
            return null;

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        return storeId;
    }
}
