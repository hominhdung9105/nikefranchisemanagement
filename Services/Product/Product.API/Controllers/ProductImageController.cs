using MediatR;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Features.ProductImages;
using Product.Domain.Entities;

namespace Product.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImageController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductImageController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{productId}")]
        public async Task<IActionResult> AddImage(Guid productId, [FromBody] ProductImage image)
        {
            var result = await _mediator.Send(new AddProductImageCommand(productId, image));
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveImage(Guid id)
        {
            await _mediator.Send(new RemoveProductImageCommand(id));
            return NoContent();
        }

        [HttpPut("{id}/primary")]
        public async Task<IActionResult> SetPrimary(Guid id)
        {
            await _mediator.Send(new SetPrimaryProductImageCommand(id));
            return NoContent();
        }
    }
}
