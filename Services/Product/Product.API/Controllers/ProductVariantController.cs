using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Features.ProductVariants;
using Product.Domain.Entities;
using Shared.Common.Exceptions;

namespace Product.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductVariantController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductVariantController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await _mediator.Send(new GetProductVariantByIdQuery(id)));

    [HttpGet("sku/{sku}")]
    public async Task<IActionResult> GetBySku(string sku)
        => Ok(await _mediator.Send(new GetProductVariantBySkuQuery(sku)));

    [HttpPost("{productId:guid}")]
    public async Task<IActionResult> AddVariant(Guid productId, [FromBody] ProductVariant variant)
        => StatusCode(StatusCodes.Status201Created, await _mediator.Send(new AddProductVariantCommand(productId, variant)));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateVariant(Guid id, [FromBody] ProductVariant variant)
    {
        if (id != variant.Id)
            throw new ApiException(ResponseError.IdMismatch);

        await _mediator.Send(new UpdateProductVariantCommand(variant));
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteProductVariantCommand(id));
        return NoContent();
    }
}
