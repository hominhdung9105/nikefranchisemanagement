using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;
using IAM.Domain.Enums;
using IAM.Application.Common.Interfaces.Repositories;

namespace IAM.Application.Features.User.Commands.ActivateUser;

public class ActivateUserCommand : IRequest<ApiResponse<string>>
{
    public Guid UserId { get; }
    public ActivateUserCommand(Guid userId) => UserId = userId;
}

public class ActivateUserCommandHandler : IRequestHandler<ActivateUserCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public ActivateUserCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<string>> Handle(ActivateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Auth.GetUserById(request.UserId)
            ?? throw new ApiException(ResponseError.UserNotFound);

        user.Status              = UserStatus.Active;
        user.LockoutEnd          = null;
        user.FailedLoginAttempts = 0;
        user.UpdatedAt           = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Success("User activated successfully");
    }
}

// ── DeactivateUser + LockUser in same file for convenience ───────────────────

public class DeactivateUserCommand : IRequest<ApiResponse<string>>
{
    public Guid UserId { get; }
    public DeactivateUserCommand(Guid userId) => UserId = userId;
}

public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeactivateUserCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<string>> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Auth.GetUserById(request.UserId)
            ?? throw new ApiException(ResponseError.UserNotFound);

        user.Status    = UserStatus.Inactive;
        user.LockoutEnd = null;
        user.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Success("User deactivated successfully");
    }
}

public class LockUserCommand : IRequest<ApiResponse<string>>
{
    public Guid UserId { get; }
    public LockUserCommand(Guid userId) => UserId = userId;
}

public class LockUserCommandHandler : IRequestHandler<LockUserCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public LockUserCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<string>> Handle(LockUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Auth.GetUserById(request.UserId)
            ?? throw new ApiException(ResponseError.UserNotFound);

        user.Status    = UserStatus.Locked;
        user.LockoutEnd = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Success("User locked successfully");
    }
}
