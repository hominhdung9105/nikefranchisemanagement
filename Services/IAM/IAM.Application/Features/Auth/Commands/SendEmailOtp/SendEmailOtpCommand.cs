using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Security;
using IAM.Application.Common.Interfaces.Services;
using IAM.Application.Features.Common.Dtos.AuthDtos;
using IAM.Domain.Entities;
using IAM.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace IAM.Application.Features.Auth.Commands.SendEmailOtp;

public class SendEmailOtpCommand : IRequest<ApiResponse<string>>
{
    public SendEmailOtpRequestDto Dto { get; }

    public SendEmailOtpCommand(SendEmailOtpRequestDto dto) => Dto = dto;
}

public class SendEmailOtpCommandHandler : IRequestHandler<SendEmailOtpCommand, ApiResponse<string>>
{
    private const int OtpExpiryMinutes = 10;

    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailOtpService _emailOtpService;
    private readonly IIamEmailService _iamEmailService;

    public SendEmailOtpCommandHandler(
        IUnitOfWork unitOfWork,
        IEmailOtpService emailOtpService,
        IIamEmailService iamEmailService)
    {
        _unitOfWork = unitOfWork;
        _emailOtpService = emailOtpService;
        _iamEmailService = iamEmailService;
    }

    public async Task<ApiResponse<string>> Handle(SendEmailOtpCommand request, CancellationToken cancellationToken)
    {
        var email = request.Dto.Email.Trim();
        var user = await _unitOfWork.Auth.GetUserBasicByEmailAsync(email)
            ?? throw new ApiException(ResponseError.UserNotFound);

        if (user.IsEmailVerified)
        {
            return ApiResponse<string>.Success("Email already verified.");
        }

        var now = DateTime.UtcNow;
        var activeOtps = await _unitOfWork.Auth.GetActiveEmailOtpsAsync(email, EmailOtpPurpose.EmailVerification, now);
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
            Purpose = EmailOtpPurpose.EmailVerification,
            CreatedAt = now,
            ExpiresAt = now.AddMinutes(OtpExpiryMinutes)
        };
        emailOtp.CodeHash = _emailOtpService.HashOtpCode(emailOtp, otpCode);

        await _unitOfWork.Auth.AddEmailOtpAsync(emailOtp);
        await _unitOfWork.SaveChangesAsync();

        await _iamEmailService.PublishEmailVerificationOtpAsync(email, user.Username, otpCode, OtpExpiryMinutes);

        return ApiResponse<string>.Success("OTP sent successfully.");
    }
}

