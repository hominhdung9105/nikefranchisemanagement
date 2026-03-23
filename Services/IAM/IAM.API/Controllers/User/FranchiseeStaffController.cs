using IAM.Application.Features.User.Commands.ActivateUser;
using IAM.Application.Features.User.Commands.CreateStaff;
using IAM.Application.Features.User.Queries.GetStaffByFranchisee;
using IAM.Application.Features.Common.Dtos.UserDtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Exceptions;

namespace IAM.API.Controllers;

/// <summary>
/// Franchisee-scoped staff management endpoints.
/// Gateway route: /api/franchisee/staff/** → iam-cluster
/// </summary>
[Route("api/franchisee/staff")]
[ApiController]
[Authorize(Roles = "Franchisee")]
public class FranchiseeStaffController : ControllerBase
{
    private readonly IMediator _mediator;
    public FranchiseeStaffController(IMediator mediator) => _mediator = mediator;

    // ─── GET /api/franchisee/staff?role=Staff|Manager ────────────────────────

    [HttpGet]
    public async Task<IActionResult> GetMyStaff([FromQuery] string? role = null)
    {
        var franchiseeId = GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        return Ok(await _mediator.Send(new GetStaffByFranchiseeQuery(franchiseeId, role)));
    }

    // ─── POST /api/franchisee/staff ──────────────────────────────────────────

    [HttpPost]
    public async Task<IActionResult> CreateStaff([FromBody] CreateStaffRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var franchiseeId = GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        var storeIdClaim = User.FindFirst("storeId")?.Value;
        if (string.IsNullOrEmpty(storeIdClaim) || !Guid.TryParse(storeIdClaim, out var storeId))
            return Unauthorized(new { message = "Cannot identify store from token." });

        request.FranchiseeId = franchiseeId;
        request.StoreId      = storeId;

        var result = await _mediator.Send(new CreateStaffCommand(request));
        return Created($"/api/user/{result.Data?.Id}", result);
    }

    // ─── PUT /api/franchisee/staff/{id} ─────────────────────────────────────

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateStaff(Guid id, [FromBody] UpdateStaffRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _mediator.Send(
            new IAM.Application.Features.User.Commands.UpdateStaff.UpdateStaffCommand(id, request));

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    // ─── POST /api/franchisee/staff/{id}/activate ────────────────────────────

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
        => Ok(await _mediator.Send(new ActivateUserCommand(id)));

    // ─── POST /api/franchisee/staff/{id}/deactivate ──────────────────────────

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id)
        => Ok(await _mediator.Send(new DeactivateUserCommand(id)));

    // ─── Helpers ─────────────────────────────────────────────────────────────

    private Guid GetFranchiseeId()
    {
        var value = User.FindFirst("franchiseeId")?.Value;
        return Guid.TryParse(value, out var id) ? id : Guid.Empty;
    }
}
