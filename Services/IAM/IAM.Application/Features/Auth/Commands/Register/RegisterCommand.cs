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
using DomainUserRole = IAM.Domain.Entities.UserRole;

namespace IAM.Application.Features.Auth.Commands.Register;

public class RegisterCommand : IRequest<ApiResponse<TokenResponseDto>>
{
    public RegisterRequestDto Dto { get; }
    public RegisterCommand(RegisterRequestDto dto) => Dto = dto;
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiResponse<TokenResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;

    public RegisterCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService)
    {
        _unitOfWork   = unitOfWork;
        _tokenService = tokenService;
    }

    public async Task<ApiResponse<TokenResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var username = request.Dto.Username.Trim();
        var email = request.Dto.Email.Trim();
        var password = request.Dto.Password.Trim();

        var exists = await _unitOfWork.Auth.IsHaveUserByUsername(username);
        if (exists)
            throw new ApiException(ResponseError.UserAlreadyExists);

        var emailExists = await _unitOfWork.Auth.GetUserBasicByEmailAsync(email);
        if (emailExists != null)
            throw new ApiException(ResponseError.EmailAlreadyExists);

        var user = new DomainUser
        {
            Id                  = Guid.NewGuid(),
            Username            = username,
            Email               = email,
            IsEmailVerified     = false,
            Status              = UserStatus.Active,
            FailedLoginAttempts = 0,
            CreatedAt           = DateTime.UtcNow
        };

        var hasher = new PasswordHasher<DomainUser>();
        user.PasswordHash = hasher.HashPassword(user, password);

        await _unitOfWork.Auth.AddUser(user);

        var roleName = string.IsNullOrWhiteSpace(request.Dto.Role) ? "Staff" : request.Dto.Role.Trim();
        var role     = await _unitOfWork.Roles.GetRoleByNameAsync(roleName)
            ?? throw new ApiException(ResponseError.RoleNotFound);

        user.UserRoles.Add(new DomainUserRole { UserId = user.Id, RoleId = role.Id });
        await _unitOfWork.SaveChangesAsync();

        var accessToken  = _tokenService.GenerateAccessToken(user);
        var refreshToken = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(64));

        await _unitOfWork.Auth.AddToken(new DomainRefreshToken
        {
            Id        = Guid.NewGuid(),
            Token     = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow,
            UserId    = user.Id
        });
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<TokenResponseDto>.Success(new TokenResponseDto
        {
            AccessToken  = accessToken,
            RefreshToken = refreshToken,
            User = new UserInfoDto
            {
                Id              = user.Id.ToString(),
                Email           = user.Email,
                Username        = user.Username,
                Role            = roleName,
                FullName        = user.Username,
                PreferredRegion = null
            }
        });
    }
}

