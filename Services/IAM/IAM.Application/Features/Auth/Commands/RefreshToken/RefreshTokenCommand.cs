using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Security;
using IAM.Application.Features.Common.Dtos.AuthDtos;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;
using System.Security.Cryptography;
using DomainRefreshToken = IAM.Domain.Entities.RefreshToken;

namespace IAM.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommand : IRequest<ApiResponse<TokenResponseDto>>
{
    public RefreshTokenRequestDto Dto { get; }
    public RefreshTokenCommand(RefreshTokenRequestDto dto) => Dto = dto;
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ApiResponse<TokenResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;

    public RefreshTokenCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService)
    {
        _unitOfWork   = unitOfWork;
        _tokenService = tokenService;
    }

    public async Task<ApiResponse<TokenResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Auth.GetUserById(request.Dto.Id)
            ?? throw new ApiException(ResponseError.UserNotFound);

        var existingToken = user.RefreshTokens
            .FirstOrDefault(t => t.Token == request.Dto.RefreshToken);

        if (existingToken is null || existingToken.IsRevoked || existingToken.ExpiresAt <= DateTime.UtcNow)
            throw new ApiException(ResponseError.InvalidRefreshToken);

        existingToken.IsRevoked = true;

        var accessToken  = _tokenService.GenerateAccessToken(user);
        var newRefresh   = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var roleName     = user.UserRoles?.FirstOrDefault()?.Role?.Name ?? "Unknown";

        await _unitOfWork.Auth.AddToken(new DomainRefreshToken
        {
            Id        = Guid.NewGuid(),
            Token     = newRefresh,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow,
            UserId    = user.Id
        });
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<TokenResponseDto>.Success(new TokenResponseDto
        {
            AccessToken  = accessToken,
            RefreshToken = newRefresh,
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
        });
    }
}
