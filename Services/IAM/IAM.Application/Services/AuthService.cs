using AutoMapper;
using IAM.Application.Dtos.AuthDtos;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Security;
using IAM.Application.Interfaces.Services;
using IAM.Domain.Entities;
using IAM.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace IAM.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;

        public AuthService(
            IUnitOfWork unitOfWork,
            ITokenService tokenService,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        public async Task<TokenResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _unitOfWork.Auth.GetUserByUsernameOrEmail(request.Username)
                ?? throw new ApiException(ResponseError.InvalidAccount);

            if (user.Status != UserStatus.Active)
                throw new ApiException(ResponseError.InvalidAccount);

            if (user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow)
                throw new ApiException(ResponseError.AccountLocked);

            var verifyResult = new PasswordHasher<User>()
                .VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                var failedAttempts = user.FailedLoginAttempts + 1;
                var lockoutEnd = failedAttempts >= 5
                    ? DateTime.UtcNow.AddMinutes(15)
                    : user.LockoutEnd;

                await _unitOfWork.Auth.UpdateLoginAttemptAsync(user.Id, failedAttempts, lockoutEnd);
                await _unitOfWork.SaveChangesAsync();

                throw new ApiException(ResponseError.InvalidAccount);
            }

            if (user.FailedLoginAttempts > 0 || user.LockoutEnd.HasValue)
            {
                await _unitOfWork.Auth.UpdateLoginAttemptAsync(user.Id, 0, null);
            }

            var tokenResponse = IssueToken(user);
            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = tokenResponse.RefreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow,
                UserId = user.Id
            };

            await _unitOfWork.Auth.AddToken(refreshToken);
            await _unitOfWork.SaveChangesAsync();

            return tokenResponse;
        }

        public async Task<TokenResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            var existsByUsernameOrEmail = await _unitOfWork.Auth.IsHaveUserByUsername(request.Username);

            if (existsByUsernameOrEmail)
            {
                throw new ApiException(ResponseError.UserAlreadyExists);
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                Status = UserStatus.Active,
                FailedLoginAttempts = 0,
                CreatedAt = DateTime.UtcNow
            };

            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, request.Password);

            await _unitOfWork.Auth.AddUser(user);

            // Determine role: default to Staff if not provided
            var roleName = string.IsNullOrWhiteSpace(request.Role)
                ? "Staff"
                : request.Role.Trim();

            var role = await _unitOfWork.Roles.GetRoleByNameAsync(roleName)
                ?? throw new ApiException(ResponseError.NotFoundRole);

            user.UserRoles.Add(new UserRole
            {
                UserId = user.Id,
                RoleId = role.Id
            });

            await _unitOfWork.SaveChangesAsync();

            // In POS model, user is immediately active — issue token
            var tokenResponse = IssueToken(user);
            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = tokenResponse.RefreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow,
                UserId = user.Id
            };

            await _unitOfWork.Auth.AddToken(refreshToken);
            await _unitOfWork.SaveChangesAsync();

            return tokenResponse;
        }

        public async Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var user = await _unitOfWork.Auth.GetUserById(request.Id)
                ?? throw new ApiException(ResponseError.NotFoundUser);

            var existingToken = user.RefreshTokens
                .FirstOrDefault(token => token.Token == request.RefreshToken);

            if (existingToken is null || existingToken.IsRevoked || existingToken.ExpiresAt <= DateTime.UtcNow)
            {
                throw new ApiException(ResponseError.InvalidRefreshToken);
            }

            existingToken.IsRevoked = true;

            var tokenResponse = IssueToken(user);
            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = tokenResponse.RefreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow,
                UserId = user.Id
            };

            await _unitOfWork.Auth.AddToken(refreshToken);
            await _unitOfWork.SaveChangesAsync();

            return tokenResponse;
        }

        public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request)
        {
            var user = await _unitOfWork.Auth.GetUserById(userId)
                ?? throw new ApiException(ResponseError.NotFoundUser);

            var hasher = new PasswordHasher<User>();

            var currentPasswordCheck = hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
            if (currentPasswordCheck == PasswordVerificationResult.Failed)
            {
                throw new ApiException(ResponseError.InvalidCurrentPassword);
            }

            var oldPasswordCheck = hasher.VerifyHashedPassword(user, user.PasswordHash, request.NewPassword);
            if (oldPasswordCheck != PasswordVerificationResult.Failed)
            {
                throw new ApiException(ResponseError.NewPasswordSameAsOld);
            }

            if (!IsValidNewPassword(request.NewPassword))
            {
                throw new ApiException(ResponseError.InvalidNewPasswordPolicy);
            }

            var newPasswordHash = hasher.HashPassword(user, request.NewPassword);

            await _unitOfWork.Auth.UpdatePasswordHashAsync(userId, newPasswordHash);
            await _unitOfWork.Auth.RevokeAllRefreshTokensByUserAsync(userId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task LogoutAsync(string refreshToken)
        {
            var existingToken = await _unitOfWork.Auth.GetRefreshTokenAsync(refreshToken);
            if (existingToken == null || existingToken.IsRevoked || existingToken.ExpiresAt <= DateTime.UtcNow)
            {
                throw new ApiException(ResponseError.InvalidRefreshToken);
            }

            await _unitOfWork.Auth.RevokeRefreshTokenAsync(refreshToken);
            await _unitOfWork.SaveChangesAsync();
        }

        private static bool IsValidNewPassword(string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
            {
                return false;
            }

            var hasUpper = Regex.IsMatch(newPassword, "[A-Z]");
            var hasDigit = Regex.IsMatch(newPassword, "[0-9]");

            return hasUpper && hasDigit;
        }

        private TokenResponseDto IssueToken(User user)
        {
            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            var roleName = user.UserRoles?.FirstOrDefault()?.Role?.Name ?? "Unknown";

            return new TokenResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                User = new UserInfoDto
                {
                    Id = user.Id.ToString(),
                    Email = user.Email,
                    Username = user.Username,
                    Role = roleName,
                    StoreId = user.StaffProfile?.StoreId.ToString(),
                    FranchiseeId = user.FranchiseeProfile?.FranchiseeId.ToString()
                }
            };
        }
    }
}
