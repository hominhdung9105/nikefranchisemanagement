using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.GuestContracts.Commands.VerifyGuestContractSigningOtp;

public record VerifyGuestContractSigningOtpCommand(
    Guid ContractId,
    string AccessToken,
    string OtpCode) : IRequest<ApiResponse<GuestContractSigningVerificationResponseDto>>;

public class VerifyGuestContractSigningOtpCommandHandler
    : IRequestHandler<VerifyGuestContractSigningOtpCommand, ApiResponse<GuestContractSigningVerificationResponseDto>>
{
    private const int SigningVerificationWindowMinutes = 15;

    private readonly IFranchiseContractRepository _contractRepository;
    private readonly IContractAccessTokenService _contractAccessTokenService;
    private readonly IContractSigningOtpService _contractSigningOtpService;

    public VerifyGuestContractSigningOtpCommandHandler(
        IFranchiseContractRepository contractRepository,
        IContractAccessTokenService contractAccessTokenService,
        IContractSigningOtpService contractSigningOtpService)
    {
        _contractRepository = contractRepository;
        _contractAccessTokenService = contractAccessTokenService;
        _contractSigningOtpService = contractSigningOtpService;
    }

    public async Task<ApiResponse<GuestContractSigningVerificationResponseDto>> Handle(
        VerifyGuestContractSigningOtpCommand request,
        CancellationToken cancellationToken)
    {
        var contract = await _contractRepository.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        EnsureTokenIsValid(request.AccessToken, contract);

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

        return ApiResponse<GuestContractSigningVerificationResponseDto>.Success(
            new GuestContractSigningVerificationResponseDto
            {
                VerificationToken = verificationToken,
                ExpiresAtUtc = verificationExpiry
            });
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

    private static DateTime Min(DateTime left, DateTime right)
        => left <= right ? left : right;
}
