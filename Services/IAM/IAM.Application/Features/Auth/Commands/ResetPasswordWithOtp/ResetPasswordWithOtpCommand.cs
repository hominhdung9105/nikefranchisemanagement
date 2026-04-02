using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Security;
using IAM.Application.Common.Security;
using IAM.Application.Features.Common.Dtos.AuthDtos;
using IAM.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Common;
using Shared.Common.Exceptions;
using DomainUser = IAM.Domain.Entities.User;

namespace IAM.Application.Features.Auth.Commands.ResetPasswordWithOtp;

public class ResetPasswordWithOtpCommand : IRequest<ApiResponse<string>>
{
    public ResetPasswordWithOtpRequestDto Dto { get; }

    public ResetPasswordWithOtpCommand(ResetPasswordWithOtpRequestDto dto) => Dto = dto;
}

public class ResetPasswordWithOtpCommandHandler : IRequestHandler<ResetPasswordWithOtpCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailOtpService _emailOtpService;

    public ResetPasswordWithOtpCommandHandler(IUnitOfWork unitOfWork, IEmailOtpService emailOtpService)
    {
        _unitOfWork = unitOfWork;
        _emailOtpService = emailOtpService;
    }

    public async Task<ApiResponse<string>> Handle(ResetPasswordWithOtpCommand request, CancellationToken cancellationToken)
    {
        var email = request.Dto.Email.Trim();
        var otpCode = request.Dto.OtpCode.Trim();
        var user = await _unitOfWork.Auth.GetUserBasicByEmailAsync(email)
            ?? throw new ApiException(ResponseError.UserNotFound);

        if (!AuthPasswordPolicy.IsValid(request.Dto.NewPassword))
        {
            throw new ApiException(ResponseError.InvalidPasswordPolicy);
        }

        var now = DateTime.UtcNow;
        var activeOtp = await _unitOfWork.Auth.GetLatestActiveEmailOtpAsync(email, EmailOtpPurpose.PasswordReset, now);
        if (activeOtp == null)
        {
            throw new ApiException(ResponseError.EmailOtpExpired);
        }

        if (!_emailOtpService.VerifyOtpCode(activeOtp, otpCode))
        {
            throw new ApiException(ResponseError.EmailOtpInvalid);
        }

        var hasher = new PasswordHasher<DomainUser>();
        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.Dto.NewPassword) != PasswordVerificationResult.Failed)
        {
            throw new ApiException(ResponseError.NewPasswordSameAsOld);
        }

        activeOtp.UsedAt = now;
        await _unitOfWork.Auth.UpdateEmailOtpAsync(activeOtp);

        var newHash = hasher.HashPassword(user, request.Dto.NewPassword);
        await _unitOfWork.Auth.UpdatePasswordHashAsync(user.Id, newHash);
        await _unitOfWork.Auth.RevokeAllRefreshTokensByUserAsync(user.Id);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Success("Password reset successfully.");
    }
}

