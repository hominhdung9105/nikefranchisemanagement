using IAM.Application.Features.Auth.Commands.ChangePassword;
using IAM.Application.Features.Auth.Commands.ForgotPassword;
using IAM.Application.Features.Auth.Commands.Login;
using IAM.Application.Features.Auth.Commands.Logout;
using IAM.Application.Features.Auth.Commands.RefreshToken;
using IAM.Application.Features.Auth.Commands.Register;
using IAM.Application.Features.Auth.Commands.ResetPasswordWithOtp;
using IAM.Application.Features.Auth.Commands.SendEmailOtp;
using IAM.Application.Features.Auth.Commands.VerifyEmailOtp;
using IAM.Application.Features.Common.Dtos.AuthDtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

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

    [HttpPost("send-email-otp")]
    public async Task<IActionResult> SendEmailOtp([FromBody] SendEmailOtpRequestDto request)
        => Ok(await _mediator.Send(new SendEmailOtpCommand(request)));

    [HttpPost("verify-email-otp")]
    public async Task<IActionResult> VerifyEmailOtp([FromBody] VerifyEmailOtpRequestDto request)
        => Ok(await _mediator.Send(new VerifyEmailOtpCommand(request)));

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
        => Ok(await _mediator.Send(new ForgotPasswordCommand(request)));

    [HttpPost("reset-password-with-otp")]
    public async Task<IActionResult> ResetPasswordWithOtp([FromBody] ResetPasswordWithOtpRequestDto request)
        => Ok(await _mediator.Send(new ResetPasswordWithOtpCommand(request)));

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
        => Ok(await _mediator.Send(new RefreshTokenCommand(request)));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto request)
        => Ok(await _mediator.Send(new LogoutCommand(request.RefreshToken)));

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)
    {
        var userId = User.GetUserId();
        if (userId == Guid.Empty)
            throw new ApiException(ResponseError.Unauthorized);

        return Ok(await _mediator.Send(new ChangePasswordCommand(userId, request)));
    }
}
