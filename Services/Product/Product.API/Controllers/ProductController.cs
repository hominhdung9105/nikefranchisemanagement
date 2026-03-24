using MediatR;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Dtos.Products.Requests;
using Product.Application.Exceptions.ResponseError;
using Product.Application.Features.Products;

namespace Product.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            => Ok(await _mediator.Send(new GetAllProductsQuery(page, pageSize)));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetProductByIdQuery(id));
            return result == null ? NotFound(new ResponseError("Product not found")) : Ok(result);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(Guid categoryId)
            => Ok(await _mediator.Send(new GetProductsByCategoryQuery(categoryId)));

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string term)
            => Ok(await _mediator.Send(new SearchProductsQuery(term)));

        [HttpGet("search/advanced")]
        public async Task<IActionResult> SearchAdvanced([FromQuery] ProductSearchRequest request)
            => Ok(await _mediator.Send(new SearchProductsAdvancedQuery(request)));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
        {
            try
            {
                var result = await _mediator.Send(new CreateProductCommand(request));
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ResponseError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request)
        {
            if (id != request.Id)
                return BadRequest(new ResponseError("ID mismatch"));

            await _mediator.Send(new UpdateProductCommand(request));
            return NoContent();
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateProductStatusRequest request)
        {
            try
            {
                await _mediator.Send(new UpdateProductStatusCommand(id, request));
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new ResponseError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteProductCommand(id));
            return NoContent();
        }
    }
}
