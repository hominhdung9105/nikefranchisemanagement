using MediatR;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Exceptions.ResponseError;
using Product.Application.Features.ProductVariants;
using Product.Application.Dtos.ProductVariants.Responses;
using Product.Domain.Entities;

namespace Product.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductVariantController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductVariantController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _mediator.Send(new GetProductVariantByIdQuery(id));
            return response == null ? NotFound(new ResponseError("Variant not found")) : Ok(response);
        }

        [HttpGet("sku/{sku}")]
        public async Task<IActionResult> GetBySku(string sku)
        {
            var result = await _mediator.Send(new GetProductVariantBySkuQuery(sku));
            return result == null ? NotFound(new ResponseError("Variant with SKU not found")) : Ok(result);
        }

        [HttpPost("{productId}")]
        public async Task<IActionResult> AddVariant(Guid productId, [FromBody] ProductVariant variant)
        {
            try
            {
                var result = await _mediator.Send(new AddProductVariantCommand(productId, variant));
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ResponseError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVariant(Guid id, [FromBody] ProductVariant variant)
        {
            if (id != variant.Id)
                return BadRequest(new ResponseError("ID mismatch"));

            try
            {
                await _mediator.Send(new UpdateProductVariantCommand(variant));
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ResponseError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteProductVariantCommand(id));
            return NoContent();
        }
    }
}
