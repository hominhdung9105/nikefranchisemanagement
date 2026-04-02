using MediatR;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Features.ProductVariants;
using Shared.Common.Security;

namespace Product.API.Controllers.Internal;

[ApiController]
[Route("api/internal/product-variants")]
[InternalApiKey]
public class InternalProductVariantsController : ControllerBase
{
    private readonly IMediator _mediator;

    public InternalProductVariantsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetProductVariantByIdQuery(id));
        return Ok(result.Data);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllIds()
    {
        var result = await _mediator.Send(new GetAllProductVariantIdsQuery());
        return Ok(result.Data ?? Array.Empty<Guid>());
    }

    [HttpPost("batch")]
    public async Task<IActionResult> GetBatch([FromBody] GetProductVariantInventoryMetadataBatchQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result.Data ?? Array.Empty<ProductVariantInventoryMetadataResponse>());
    }

    [HttpGet]
    public async Task<IActionResult> GetAllActiveIds()
    {
        var result = await _mediator.Send(new GetAllActiveProductVariantIdsQuery());
        return Ok(result.Data ?? Array.Empty<Guid>());
    }
}
