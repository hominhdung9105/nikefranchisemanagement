using IAM.Application.Features.Common.Dtos.RoleDtos;
using IAM.Application.Features.Role.Commands.CreateRole;
using IAM.Application.Features.Role.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Dtos;

namespace IAM.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoleController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoleController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleRequestDto request)
    {
        var result = await _mediator.Send(new CreateRoleCommand(request));
        return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await _mediator.Send(new GetRoleByIdQuery(id)));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationRequest request)
        => Ok(await _mediator.Send(new GetAllRolesQuery(request)));
}
