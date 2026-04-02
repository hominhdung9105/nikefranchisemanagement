using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.GuestContracts.Commands.SendGuestContractSigningOtp;

public record SendGuestContractSigningOtpCommand(Guid ContractId, string AccessToken) : IRequest<ApiResponse<string>>;

public class SendGuestContractSigningOtpCommandHandler : IRequestHandler<SendGuestContractSigningOtpCommand, ApiResponse<string>>
{
    private const int SigningOtpExpiryMinutes = 10;

    private readonly IFranchiseContractRepository _contractRepository;
    private readonly IContractAccessTokenService _contractAccessTokenService;
    private readonly IContractSigningOtpService _contractSigningOtpService;
    private readonly IEmailService _emailService;

    public SendGuestContractSigningOtpCommandHandler(
        IFranchiseContractRepository contractRepository,
        IContractAccessTokenService contractAccessTokenService,
        IContractSigningOtpService contractSigningOtpService,
        IEmailService emailService)
    {
        _contractRepository = contractRepository;
        _contractAccessTokenService = contractAccessTokenService;
        _contractSigningOtpService = contractSigningOtpService;
        _emailService = emailService;
    }

    public async Task<ApiResponse<string>> Handle(SendGuestContractSigningOtpCommand request, CancellationToken cancellationToken)
    {
        var contract = await _contractRepository.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        EnsureTokenIsValid(request.AccessToken, contract);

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

        return ApiResponse<string>.Success("OTP sent successfully.");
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
