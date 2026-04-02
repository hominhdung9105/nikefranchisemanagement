using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Security;
using IAM.Application.Common.Interfaces.Services;
using IAM.Application.Features.Common.Dtos.AuthDtos;
using IAM.Domain.Entities;
using IAM.Domain.Enums;
using MediatR;
using Shared.Common;

namespace IAM.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommand : IRequest<ApiResponse<string>>
{
    public ForgotPasswordRequestDto Dto { get; }

    public ForgotPasswordCommand(ForgotPasswordRequestDto dto) => Dto = dto;
}

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, ApiResponse<string>>
{
    private const int OtpExpiryMinutes = 10;

    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailOtpService _emailOtpService;
    private readonly IIamEmailService _iamEmailService;

    public ForgotPasswordCommandHandler(
        IUnitOfWork unitOfWork,
        IEmailOtpService emailOtpService,
        IIamEmailService iamEmailService)
    {
        _unitOfWork = unitOfWork;
        _emailOtpService = emailOtpService;
        _iamEmailService = iamEmailService;
    }

    public async Task<ApiResponse<string>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var email = request.Dto.Email.Trim();
        var user = await _unitOfWork.Auth.GetUserBasicByEmailAsync(email);
        if (user == null)
        {
            return ApiResponse<string>.Success("If the email exists, an OTP has been sent.");
        }

        var now = DateTime.UtcNow;
        var activeOtps = await _unitOfWork.Auth.GetActiveEmailOtpsAsync(email, EmailOtpPurpose.PasswordReset, now);
        foreach (var activeOtp in activeOtps)
        {
            activeOtp.InvalidatedAt = now;
            await _unitOfWork.Auth.UpdateEmailOtpAsync(activeOtp);
        }

        var otpCode = _emailOtpService.GenerateOtpCode();
        var emailOtp = new EmailOtp
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Email = email,
            Purpose = EmailOtpPurpose.PasswordReset,
            CreatedAt = now,
            ExpiresAt = now.AddMinutes(OtpExpiryMinutes)
        };
        emailOtp.CodeHash = _emailOtpService.HashOtpCode(emailOtp, otpCode);

        await _unitOfWork.Auth.AddEmailOtpAsync(emailOtp);
        await _unitOfWork.SaveChangesAsync();

        await _iamEmailService.PublishPasswordResetOtpAsync(email, user.Username, otpCode, OtpExpiryMinutes);

        return ApiResponse<string>.Success("If the email exists, an OTP has been sent.");
    }
}

