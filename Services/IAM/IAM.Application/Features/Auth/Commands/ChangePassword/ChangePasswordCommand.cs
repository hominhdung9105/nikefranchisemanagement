using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.AuthDtos;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Common;
using Shared.Common.Exceptions;
using System.Text.RegularExpressions;
using DomainUser = IAM.Domain.Entities.User;

namespace IAM.Application.Features.Auth.Commands.ChangePassword;

public class ChangePasswordCommand : IRequest<ApiResponse<string>>
{
    public Guid UserId { get; }
    public ChangePasswordRequestDto Dto { get; }

    public ChangePasswordCommand(Guid userId, ChangePasswordRequestDto dto)
    {
        UserId = userId;
        Dto    = dto;
    }
}

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public ChangePasswordCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<string>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Auth.GetUserById(request.UserId)
            ?? throw new ApiException(ResponseError.UserNotFound);

        var hasher = new PasswordHasher<DomainUser>();

        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.Dto.CurrentPassword) == PasswordVerificationResult.Failed)
            throw new ApiException(ResponseError.InvalidCurrentPassword);

        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.Dto.NewPassword) != PasswordVerificationResult.Failed)
            throw new ApiException(ResponseError.NewPasswordSameAsOld);

        if (!IsValidPassword(request.Dto.NewPassword))
            throw new ApiException(ResponseError.InvalidPasswordPolicy);

        var newHash = hasher.HashPassword(user, request.Dto.NewPassword);
        await _unitOfWork.Auth.UpdatePasswordHashAsync(request.UserId, newHash);
        await _unitOfWork.Auth.RevokeAllRefreshTokensByUserAsync(request.UserId);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Success("Password changed successfully");
    }

    private static bool IsValidPassword(string pwd)
        => !string.IsNullOrWhiteSpace(pwd)
           && pwd.Length >= 8
           && Regex.IsMatch(pwd, "[A-Z]")
           && Regex.IsMatch(pwd, "[0-9]");
}
