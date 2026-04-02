using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Security;
using IAM.Application.Features.Common.Dtos.AuthDtos;
using IAM.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Common;
using Shared.Common.Exceptions;
using System.Security.Cryptography;
using DomainRefreshToken = IAM.Domain.Entities.RefreshToken;
using DomainUser = IAM.Domain.Entities.User;

namespace IAM.Application.Features.Auth.Commands.Login;

public class LoginCommand : IRequest<ApiResponse<TokenResponseDto>>
{
    public LoginRequestDto Dto { get; }
    public LoginCommand(LoginRequestDto dto) => Dto = dto;
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<TokenResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService)
    {
        _unitOfWork   = unitOfWork;
        _tokenService = tokenService;
    }

    public async Task<ApiResponse<TokenResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Auth.GetUserByUsernameOrEmail(request.Dto.Username)
            ?? throw new ApiException(ResponseError.InvalidAccount);

        if (user.Status != UserStatus.Active)
            throw new ApiException(ResponseError.InvalidAccount);

        if (user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow)
            throw new ApiException(ResponseError.AccountLocked);

        var verifyResult = new PasswordHasher<DomainUser>()
            .VerifyHashedPassword(user, user.PasswordHash, request.Dto.Password);

        if (verifyResult == PasswordVerificationResult.Failed)
        {
            var failedAttempts = user.FailedLoginAttempts + 1;
            var lockoutEnd     = failedAttempts >= 5 ? DateTime.UtcNow.AddMinutes(15) : user.LockoutEnd;
            await _unitOfWork.Auth.UpdateLoginAttemptAsync(user.Id, failedAttempts, lockoutEnd);
            await _unitOfWork.SaveChangesAsync();
            throw new ApiException(ResponseError.InvalidAccount);
        }

        if (user.FailedLoginAttempts > 0 || user.LockoutEnd.HasValue)
            await _unitOfWork.Auth.UpdateLoginAttemptAsync(user.Id, 0, null);

        var tokenResponse = IssueToken(user);
        await SaveRefreshToken(user.Id, tokenResponse.RefreshToken);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<TokenResponseDto>.Success(tokenResponse);
    }

    private TokenResponseDto IssueToken(DomainUser user)
    {
        var accessToken  = _tokenService.GenerateAccessToken(user);
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var roleName     = user.UserRoles?.FirstOrDefault()?.Role?.Name ?? "Unknown";

        return new TokenResponseDto
        {
            AccessToken  = accessToken,
            RefreshToken = refreshToken,
            User = new UserInfoDto
            {
                Id              = user.Id.ToString(),
                Email           = user.Email,
                Username        = user.Username,
                Role            = roleName,
                FullName        = user.SystemProfile?.FullName ?? user.StaffProfile?.FullName ?? user.FranchiseeProfile?.FullName,
                PreferredRegion = user.SystemProfile?.PreferredRegion,
                StoreId         = user.StaffProfile?.StoreId.ToString() ?? user.FranchiseeProfile?.StoreId?.ToString(),
                FranchiseeId    = user.StaffProfile?.AssignedBy?.ToString() ?? user.FranchiseeProfile?.FranchiseeId.ToString()
            }
        };
    }

    private async Task SaveRefreshToken(Guid userId, string token)
    {
        await _unitOfWork.Auth.AddToken(new DomainRefreshToken
        {
            Id        = Guid.NewGuid(),
            Token     = token,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow,
            UserId    = userId
        });
    }
}
