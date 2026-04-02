using Franchise.Application.Features.Franchisee.Commands.UploadSignedContract;
using Franchise.Application.Features.Common.Dtos;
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
    private readonly IContractSigningOtpService _contractSigningOtpService;
    private readonly IEmailService _emailService;

    private const int SigningOtpExpiryMinutes = 10;
    private const int SigningVerificationWindowMinutes = 15;

    public GuestContractsController(
        IMediator mediator,
        IFranchiseContractRepository contractRepository,
        IContractAccessTokenService contractAccessTokenService,
        IContractSigningOtpService contractSigningOtpService,
        IEmailService emailService)
    {
        _mediator = mediator;
        _contractRepository = contractRepository;
        _contractAccessTokenService = contractAccessTokenService;
        _contractSigningOtpService = contractSigningOtpService;
        _emailService = emailService;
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
            contract.SigningTokenExpiresAt,
            RecipientEmailMasked = MaskEmail(contract.Franchisee.Email),
            RequiresOtpVerification = true
        });
    }

    [HttpPost("{id:guid}/signing-otp")]
    public async Task<IActionResult> SendSigningOtp(
        Guid id,
        [FromQuery] string token)
    {
        var contract = await _contractRepository.GetContractByIdAsync(id);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        EnsureTokenIsValid(token, contract);

        var now = DateTime.UtcNow;
        var otpCode = _contractSigningOtpService.GenerateOtpCode();

        contract.SigningOtpHash = _contractSigningOtpService.HashOtpCode(contract, otpCode);
        contract.SigningOtpRequestedAt = now;
        contract.SigningOtpExpiresAt = now.AddMinutes(SigningOtpExpiryMinutes);
        contract.SigningOtpVerifiedAt = null;
        contract.SigningOtpVerificationId = null;
        contract.SigningOtpVerificationExpiresAt = null;

        await _contractRepository.UpdateContractAsync(contract);
        await _emailService.PublishContractSigningOtpAsync(
            contract.Franchisee.Email,
            contract.Franchisee.FullName,
            contract.Code,
            otpCode,
            SigningOtpExpiryMinutes);

        return Ok(Shared.Common.ApiResponse<string>.Success("OTP sent successfully."));
    }

    [HttpPost("{id:guid}/signing-otp/verify")]
    public async Task<IActionResult> VerifySigningOtp(
        Guid id,
        [FromQuery] string token,
        [FromBody] GuestContractSigningOtpVerifyRequestDto request)
    {
        var contract = await _contractRepository.GetContractByIdAsync(id);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        EnsureTokenIsValid(token, contract);

        if (string.IsNullOrWhiteSpace(contract.SigningOtpHash) ||
            !contract.SigningOtpExpiresAt.HasValue ||
            contract.SigningOtpExpiresAt <= DateTime.UtcNow)
        {
            throw new ApiException(ResponseError.ContractSigningOtpExpired);
        }

        if (!_contractSigningOtpService.VerifyOtpCode(contract, request.OtpCode.Trim(), contract.SigningOtpHash))
            throw new ApiException(ResponseError.ContractSigningOtpInvalid);

        var now = DateTime.UtcNow;
        var verificationExpiry = contract.SigningTokenExpiresAt.HasValue
            ? Min(contract.SigningTokenExpiresAt.Value, now.AddMinutes(SigningVerificationWindowMinutes))
            : now.AddMinutes(SigningVerificationWindowMinutes);

        contract.SigningOtpVerifiedAt = now;
        contract.SigningOtpVerificationId = Guid.NewGuid();
        contract.SigningOtpVerificationExpiresAt = verificationExpiry;
        contract.SigningOtpHash = null;
        contract.SigningOtpExpiresAt = null;

        await _contractRepository.UpdateContractAsync(contract);

        var verificationToken = _contractAccessTokenService.GenerateSigningVerificationToken(
            contract.Id,
            contract.SigningTokenId,
            contract.SigningOtpVerificationId.Value,
            verificationExpiry);

        return Ok(Shared.Common.ApiResponse<GuestContractSigningVerificationResponseDto>.Success(
            new GuestContractSigningVerificationResponseDto
            {
                VerificationToken = verificationToken,
                ExpiresAtUtc = verificationExpiry
            }));
    }

    [HttpPost("{id:guid}/signed-pdf")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadSignedPdf(
        Guid id,
        [FromQuery] string token,
        [FromQuery] string verificationToken,
        [FromForm] IFormFile file)
    {
        var contract = await _contractRepository.GetContractByIdAsync(id);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        EnsureTokenIsValid(token, contract);
        EnsureSigningVerificationIsValid(verificationToken, contract);

        return Ok(await _mediator.Send(new UploadSignedContractCommand(
            file,
            id,
            Guid.Empty,
            token,
            verificationToken,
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

    private void EnsureSigningVerificationIsValid(string verificationToken, Franchise.Domain.Entities.FranchiseContract contract)
    {
        if (!contract.SigningOtpVerificationId.HasValue ||
            !contract.SigningOtpVerificationExpiresAt.HasValue ||
            contract.SigningOtpVerificationExpiresAt <= DateTime.UtcNow)
        {
            throw new ApiException(ResponseError.ContractSigningVerificationRequired);
        }

        if (!_contractAccessTokenService.TryValidateSigningVerificationToken(
                verificationToken,
                contract.Id,
                contract.SigningTokenId,
                contract.SigningOtpVerificationId.Value,
                contract.SigningOtpVerificationExpiresAt.Value))
        {
            throw new ApiException(ResponseError.ContractSigningVerificationRequired);
        }
    }

    private static DateTime Min(DateTime left, DateTime right)
    {
        return left <= right ? left : right;
    }

    private static string MaskEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return string.Empty;
        }

        var atIndex = email.IndexOf('@');
        if (atIndex <= 1 || atIndex == email.Length - 1)
        {
            return email;
        }

        var localPart = email[..atIndex];
        var domainPart = email[atIndex..];
        var visiblePrefixLength = Math.Min(2, localPart.Length);
        var visiblePrefix = localPart[..visiblePrefixLength];

        return $"{visiblePrefix}{new string('*', Math.Max(1, localPart.Length - visiblePrefixLength))}{domainPart}";
    }
}

