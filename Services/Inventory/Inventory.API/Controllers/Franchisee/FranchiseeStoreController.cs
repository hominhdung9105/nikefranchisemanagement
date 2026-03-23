using Inventory.Application.Features.Admin.Queries.GetStoresByFranchisee;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Extensions;

namespace Inventory.API.Controllers.Franchisee;

[ApiController]
[Route("api/franchisee/stores")]
[Authorize(Roles = "Franchisee")]
public class FranchiseeStoreController : ControllerBase
{
    private readonly IMediator _mediator;
    public FranchiseeStoreController(IMediator mediator) => _mediator = mediator;

    /// <summary>Franchisee xem danh sách store của mình</summary>
    [HttpGet]
    public async Task<IActionResult> GetMyStores()
    {
        var franchiseeId = User.GetFranchiseeId();
        return Ok(await _mediator.Send(new GetStoresByFranchiseeQuery(franchiseeId)));
    }
}
