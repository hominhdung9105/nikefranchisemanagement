using Franchise.Application.Features.Franchisee.Commands.UploadSignedContract;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Exceptions;

namespace Franchise.API.Controllers.Guest;

[Route("api/guest/contracts")]
[ApiController]
public class GuestContractsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IFranchiseContractRepository _contractRepository;
    private readonly IContractAccessTokenService _contractAccessTokenService;

    public GuestContractsController(
        IMediator mediator,
        IFranchiseContractRepository contractRepository,
        IContractAccessTokenService contractAccessTokenService)
    {
        _mediator = mediator;
        _contractRepository = contractRepository;
        _contractAccessTokenService = contractAccessTokenService;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetContract(Guid id, [FromQuery] string token)
    {
        var contract = await _contractRepository.GetContractByIdAsync(id);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        EnsureTokenIsValid(token, contract);

        return Ok(new
        {
            contract.Id,
            contract.Code,
            Status = contract.Status.ToString(),
            contract.ContractFileUrl,
            contract.SigningTokenExpiresAt
        });
    }

    [HttpPost("{id:guid}/signed-pdf")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadSignedPdf(Guid id, [FromQuery] string token, [FromForm] IFormFile file)
    {
        var contract = await _contractRepository.GetContractByIdAsync(id);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        EnsureTokenIsValid(token, contract);

        return Ok(await _mediator.Send(new UploadSignedContractCommand(
            file,
            id,
            Guid.Empty,
            token,
            skipOwnershipValidation: true)));
    }

    private void EnsureTokenIsValid(string token, Franchise.Domain.Entities.FranchiseContract contract)
    {
        if (contract.SigningTokenUsedAt.HasValue)
            throw new ApiException(ResponseError.ContractAlreadySigned);

        if (!contract.SigningTokenExpiresAt.HasValue || contract.SigningTokenExpiresAt <= DateTime.UtcNow)
            throw new ApiException(ResponseError.TokenExpired);

        if (!_contractAccessTokenService.TryValidateContractAccessToken(
                token,
                contract.Id,
                contract.SigningTokenId,
                contract.SigningTokenExpiresAt.Value))
        {
            throw new ApiException(ResponseError.Unauthorized);
        }
    }
}

