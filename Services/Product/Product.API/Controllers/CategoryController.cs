using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Dtos.Categories.Requests;
using Product.Application.Features.Categories;
using Shared.Common.Exceptions;

namespace Product.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoryController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _mediator.Send(new GetAllCategoriesQuery()));

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] CategorySearchRequest request)
        => Ok(await _mediator.Send(new SearchCategoriesQuery(request)));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await _mediator.Send(new GetCategoryByIdQuery(id)));

    [HttpGet("tree")]
    public async Task<IActionResult> GetTree()
        => Ok(await _mediator.Send(new GetCategoryTreeQuery()));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
        => StatusCode(StatusCodes.Status201Created, await _mediator.Send(new CreateCategoryCommand(request)));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryRequest request)
    {
        if (id != request.Id)
            throw new ApiException(ResponseError.IdMismatch);

        await _mediator.Send(new UpdateCategoryCommand(request));
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteCategoryCommand(id));
        return NoContent();
    }
}
