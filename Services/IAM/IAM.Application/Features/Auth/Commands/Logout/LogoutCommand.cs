using IAM.Application.Common.Interfaces.Repositories;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace IAM.Application.Features.Auth.Commands.Logout;

public class LogoutCommand : IRequest<ApiResponse<string>>
{
    public string RefreshToken { get; }
    public LogoutCommand(string refreshToken) => RefreshToken = refreshToken;
}

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public LogoutCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<string>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var token = await _unitOfWork.Auth.GetRefreshTokenAsync(request.RefreshToken);
        if (token == null || token.IsRevoked || token.ExpiresAt <= DateTime.UtcNow)
            throw new ApiException(ResponseError.InvalidRefreshToken);

        await _unitOfWork.Auth.RevokeRefreshTokenAsync(request.RefreshToken);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Success("Logged out successfully");
    }
}
