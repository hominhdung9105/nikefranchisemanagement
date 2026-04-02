using Inventory.Application.Features.Common.Dtos;
using Inventory.Application.Features.Inventory.Queries.SearchInventory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers.Admin;

[ApiController]
[Route("api/admin/inventory")]
[Authorize(Roles = "Admin")]
public class AdminInventoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminInventoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> SearchInventory([FromQuery] InventorySearchRequest request)
        => Ok(await _mediator.Send(new SearchInventoryQuery(request)));
}
