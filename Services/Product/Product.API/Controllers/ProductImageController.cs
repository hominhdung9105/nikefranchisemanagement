using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Features.ProductImages;
using Product.Domain.Entities;

namespace Product.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductImageController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductImageController(IMediator mediator) => _mediator = mediator;

    [HttpPost("{productId:guid}")]
    public async Task<IActionResult> AddImage(Guid productId, [FromBody] ProductImage image)
        => StatusCode(StatusCodes.Status201Created, await _mediator.Send(new AddProductImageCommand(productId, image)));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> RemoveImage(Guid id)
    {
        await _mediator.Send(new RemoveProductImageCommand(id));
        return NoContent();
    }

    [HttpPut("{id:guid}/primary")]
    public async Task<IActionResult> SetPrimary(Guid id)
    {
        await _mediator.Send(new SetPrimaryProductImageCommand(id));
        return NoContent();
    }
}
