using IAM.Application.Features.Auth.Commands.ChangePassword;
using IAM.Application.Features.Auth.Commands.Login;
using IAM.Application.Features.Auth.Commands.Logout;
using IAM.Application.Features.Auth.Commands.RefreshToken;
using IAM.Application.Features.Auth.Commands.Register;
using IAM.Application.Features.Common.Dtos.AuthDtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IAM.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuthController(IMediator mediator) => _mediator = mediator;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        => Ok(await _mediator.Send(new LoginCommand(request)));

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        => Ok(await _mediator.Send(new RegisterCommand(request)));

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
        => Ok(await _mediator.Send(new RefreshTokenCommand(request)));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto request)
    {
        await _mediator.Send(new LogoutCommand(request.RefreshToken));
        return NoContent();
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        return Ok(await _mediator.Send(new ChangePasswordCommand(userId, request)));
    }
}
