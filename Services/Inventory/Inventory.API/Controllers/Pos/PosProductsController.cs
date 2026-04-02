using Inventory.Application.Features.Common.Dtos;
using Inventory.Application.Features.Pos.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Inventory.API.Controllers.Pos;

[ApiController]
[Route("api/pos/products")]
[Authorize(Roles = "Staff,Manager")]
public class PosProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PosProductsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] PosProductSearchRequest request)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        return Ok(await _mediator.Send(new SearchPosProductsQuery(storeId, request)));
    }

    [HttpGet("{variantId:guid}")]
    public async Task<IActionResult> GetByVariantId(Guid variantId)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        return Ok(await _mediator.Send(new GetPosProductDetailQuery(storeId, variantId)));
    }
}
