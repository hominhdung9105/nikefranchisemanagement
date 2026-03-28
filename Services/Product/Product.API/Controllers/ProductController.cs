using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Dtos.Products.Requests;
using Product.Application.Features.Products;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;

namespace Product.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationRequest request)
        => Ok(await _mediator.Send(new GetAllProductsQuery(request)));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await _mediator.Send(new GetProductByIdQuery(id)));

    [HttpGet("category/{categoryId:guid}")]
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
        => StatusCode(StatusCodes.Status201Created, await _mediator.Send(new CreateProductCommand(request)));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request)
    {
        if (id != request.Id)
            throw new ApiException(ResponseError.IdMismatch);

        await _mediator.Send(new UpdateProductCommand(request));
        return NoContent();
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateProductStatusRequest request)
    {
        await _mediator.Send(new UpdateProductStatusCommand(id, request));
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteProductCommand(id));
        return NoContent();
    }
}
