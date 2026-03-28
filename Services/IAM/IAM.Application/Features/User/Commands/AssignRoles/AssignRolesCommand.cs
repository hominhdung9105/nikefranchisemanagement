using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.RoleDtos;
using IAM.Domain.Entities;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace IAM.Application.Features.User.Commands.AssignRoles;

public class AssignRolesCommand : IRequest<ApiResponse<string>>
{
    public Guid UserId { get; }
    public AssignRolesRequestDto Dto { get; }

    public AssignRolesCommand(Guid userId, AssignRolesRequestDto dto)
    {
        UserId = userId;
        Dto    = dto;
    }
}

public class AssignRolesCommandHandler : IRequestHandler<AssignRolesCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public AssignRolesCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<string>> Handle(AssignRolesCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Auth.GetUserById(request.UserId)
            ?? throw new ApiException(ResponseError.UserNotFound);

        if (request.Dto.RoleIds.Count == 0)
            return ApiResponse<string>.Success("No roles to assign");

        var roles = await _unitOfWork.Roles.GetRolesByIdsAsync(request.Dto.RoleIds);
        if (roles.Count != request.Dto.RoleIds.Count)
            throw new ApiException(ResponseError.RoleNotFound);

        var existing = new HashSet<Guid>(user.UserRoles.Select(ur => ur.RoleId));
        foreach (var role in roles)
        {
            if (existing.Add(role.Id))
                user.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Success("Roles assigned successfully");
    }
}
