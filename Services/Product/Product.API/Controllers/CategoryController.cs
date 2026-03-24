using MediatR;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Dtos.Categories.Requests;
using Product.Application.Exceptions.ResponseError;
using Product.Application.Features.Categories;

namespace Product.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _mediator.Send(new GetAllCategoriesQuery()));

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] CategorySearchRequest request)
            => Ok(await _mediator.Send(new SearchCategoriesQuery(request)));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery(id));
            return result == null ? NotFound(new ResponseError("Category not found")) : Ok(result);
        }

        [HttpGet("tree")]
        public async Task<IActionResult> GetTree()
            => Ok(await _mediator.Send(new GetCategoryTreeQuery()));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
        {
            var result = await _mediator.Send(new CreateCategoryCommand(request));
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryRequest request)
        {
            if (id != request.Id)
                return BadRequest(new ResponseError("ID mismatch"));

            await _mediator.Send(new UpdateCategoryCommand(request));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteCategoryCommand(id));
            return NoContent();
        }
    }
}
