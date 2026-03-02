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
using System.Linq;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;

namespace IAM.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;
        private readonly IEventBus _eventBus;

        public AuthService(
            IUnitOfWork unitOfWork,
            ITokenService tokenService,
            IEmailService emailService,
            IMapper mapper,
            IEventBus eventBus)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _emailService = emailService;
            _mapper = mapper;
            _eventBus = eventBus;
        }

        public async Task<TokenResponseDto> LoginAsync(LoginRequestDto request)
        { 
            var user = await _unitOfWork.Auth.GetUserByUsernameOrEmail(request.Username)
                ?? throw new ApiException(ResponseError.InvalidAccount);

            if (user.Status != UserStatus.Active)
                throw new ApiException(ResponseError.InvalidAccount);

            var verifyResult = new PasswordHasher<User>()
                .VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (verifyResult == PasswordVerificationResult.Failed)
                throw new ApiException(ResponseError.InvalidAccount);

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
            // Check existing user by username or email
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
                Status = UserStatus.Inactive,
                FailedLoginAttempts = 0,
                CreatedAt = DateTime.UtcNow
            };

            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, request.Password);

            await _unitOfWork.Auth.AddUser(user);

            // Determine role: default to Customer if not provided
            var roleName = string.IsNullOrWhiteSpace(request.Role)
                ? "Customer"
                : request.Role.Trim();

            var role = await _unitOfWork.Roles.GetRoleByNameAsync(roleName)
                ?? throw new ApiException(ResponseError.NotFoundRole);

            user.UserRoles.Add(new UserRole
            {
                UserId = user.Id,
                RoleId = role.Id
            });

            // Generate OTP for email verification
            var otpCode = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            user.EmailOtpCode = otpCode;
            user.EmailOtpExpiresAt = DateTime.UtcNow.AddMinutes(10);
            user.EmailOtpVerified = false;

            await _unitOfWork.SaveChangesAsync();

            // Send OTP email
            await _emailService.SendAsync(
                user.Email,
                "Xác th?c tài kho?n - Nike Franchise Management",
                GetHtmlEmailTemplate(user.Username, otpCode));

            // Return empty tokens for now; user must verify OTP to get real tokens
            return new TokenResponseDto
            {
                AccessToken = string.Empty,
                RefreshToken = string.Empty,
                Id = user.Id.ToString()
            };
        }

        public async Task<TokenResponseDto> VerifyEmailOtpAsync(VerifyEmailOtpRequestDto request)
        {
            var user = await _unitOfWork.Auth.GetUserByEmail(request.Email)
                ?? throw new ApiException(ResponseError.NotFoundUser);

            if (user.EmailOtpVerified)
            {
                // Already verified, just issue token
                var alreadyVerifiedToken = IssueToken(user);
                var existingRefresh = new RefreshToken
                {
                    Id = Guid.NewGuid(),
                    Token = alreadyVerifiedToken.RefreshToken,
                    ExpiresAt = DateTime.UtcNow.AddDays(7),
                    IsRevoked = false,
                    CreatedAt = DateTime.UtcNow,
                    UserId = user.Id
                };

                await _unitOfWork.Auth.AddToken(existingRefresh);
                await _unitOfWork.SaveChangesAsync();

                return alreadyVerifiedToken;
            }

            if (string.IsNullOrWhiteSpace(user.EmailOtpCode) ||
                user.EmailOtpExpiresAt is null ||
                user.EmailOtpExpiresAt <= DateTime.UtcNow ||
                !string.Equals(user.EmailOtpCode, request.OtpCode, StringComparison.Ordinal))
            {
                throw new ApiException(ResponseError.InvalidOtp);
            }

            user.EmailOtpVerified = true;
            user.Status = UserStatus.Active;
            user.EmailOtpCode = null;
            user.EmailOtpExpiresAt = null;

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

            // Publish UserRegisteredIntegrationEvent
            var userRole = user.UserRoles.FirstOrDefault();
            var roleName = userRole != null 
                ? (await _unitOfWork.Roles.GetRoleByIdAsync(userRole.RoleId))?.Name ?? "Customer"
                : "Customer";

            var userRegisteredEvent = new UserRegisteredIntegrationEvent
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = roleName
            };

            await _eventBus.PublishAsync(userRegisteredEvent);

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

        private TokenResponseDto IssueToken(User user)
        {
            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            return new TokenResponseDto
            {
            
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Id = user.Id.ToString()
            };
        }

        private static string GetHtmlEmailTemplate(string username, string otpCode)
        {
            return $"""
<div style="font-family: Arial, sans-serif; line-height: 1.5;">
    <h2>Xác th?c tài kho?n</h2>
    <p>Xin chào {username},</p>
    <p>Mã OTP c?a b?n là:</p>
    <div style="font-size: 24px; font-weight: bold;">{otpCode}</div>
    <p>Mã s? h?t h?n sau 10 phút.</p>
</div>
""";
        }
    }
}
