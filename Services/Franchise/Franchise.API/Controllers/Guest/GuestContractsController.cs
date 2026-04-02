using Franchise.Application.Features.GuestContracts.Commands.SendGuestContractSigningOtp;
using Franchise.Application.Features.GuestContracts.Commands.VerifyGuestContractSigningOtp;
using Franchise.Application.Features.GuestContracts.Queries.GetGuestContract;
using Franchise.Application.Features.Franchisee.Commands.UploadSignedContract;
using Franchise.Application.Features.Common.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers.Guest;

[Route("api/guest/contracts")]
[ApiController]
public class GuestContractsController : ControllerBase
{
    private readonly IMediator _mediator;

    public GuestContractsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetContract(Guid id, [FromQuery] string token)
        => Ok(await _mediator.Send(new GetGuestContractQuery(id, token)));

    [HttpPost("{id:guid}/signing-otp")]
    public async Task<IActionResult> SendSigningOtp(
        Guid id,
        [FromQuery] string token)
        => Ok(await _mediator.Send(new SendGuestContractSigningOtpCommand(id, token)));

    [HttpPost("{id:guid}/signing-otp/verify")]
    public async Task<IActionResult> VerifySigningOtp(
        Guid id,
        [FromQuery] string token,
        [FromBody] GuestContractSigningOtpVerifyRequestDto request)
        => Ok(await _mediator.Send(new VerifyGuestContractSigningOtpCommand(id, token, request.OtpCode)));

    [HttpPost("{id:guid}/signed-pdf")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadSignedPdf(
        Guid id,
        [FromQuery] string token,
        [FromQuery] string verificationToken,
        [FromForm] IFormFile file)
        => Ok(await _mediator.Send(new UploadSignedContractCommand(
            file,
            id,
            Guid.Empty,
            token,
            verificationToken,
            skipOwnershipValidation: true)));
}

