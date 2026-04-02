using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Security;
using IAM.Application.Features.Common.Dtos.AuthDtos;
using IAM.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace IAM.Application.Features.Auth.Commands.VerifyEmailOtp;

public class VerifyEmailOtpCommand : IRequest<ApiResponse<string>>
{
    public VerifyEmailOtpRequestDto Dto { get; }

    public VerifyEmailOtpCommand(VerifyEmailOtpRequestDto dto) => Dto = dto;
}

public class VerifyEmailOtpCommandHandler : IRequestHandler<VerifyEmailOtpCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailOtpService _emailOtpService;

    public VerifyEmailOtpCommandHandler(IUnitOfWork unitOfWork, IEmailOtpService emailOtpService)
    {
        _unitOfWork = unitOfWork;
        _emailOtpService = emailOtpService;
    }

    public async Task<ApiResponse<string>> Handle(VerifyEmailOtpCommand request, CancellationToken cancellationToken)
    {
        var email = request.Dto.Email.Trim();
        var otpCode = request.Dto.OtpCode.Trim();
        var user = await _unitOfWork.Auth.GetUserBasicByEmailAsync(email)
            ?? throw new ApiException(ResponseError.UserNotFound);

        if (user.IsEmailVerified)
        {
            return ApiResponse<string>.Success("Email already verified.");
        }

        var now = DateTime.UtcNow;
        var activeOtp = await _unitOfWork.Auth.GetLatestActiveEmailOtpAsync(email, EmailOtpPurpose.EmailVerification, now);
        if (activeOtp == null)
        {
            throw new ApiException(ResponseError.EmailOtpExpired);
        }

        if (!_emailOtpService.VerifyOtpCode(activeOtp, otpCode))
        {
            throw new ApiException(ResponseError.EmailOtpInvalid);
        }

        activeOtp.UsedAt = now;
        await _unitOfWork.Auth.UpdateEmailOtpAsync(activeOtp);
        await _unitOfWork.Auth.MarkEmailVerifiedAsync(user.Id, now);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Success("Email verified successfully.");
    }
}

