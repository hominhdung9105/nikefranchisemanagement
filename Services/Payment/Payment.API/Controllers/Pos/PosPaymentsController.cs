using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Payments.Queries;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Payment.API.Controllers.Pos;

[ApiController]
[Route("api/pos/orders")]
[Authorize(Roles = "Staff,Manager")]
public class PosPaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PosPaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{orderId:guid}/payment")]
    public async Task<IActionResult> GetOrderPayment(Guid orderId)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        return Ok(await _mediator.Send(new GetPaymentByOrderIdQuery(orderId, storeId)));
    }
}
