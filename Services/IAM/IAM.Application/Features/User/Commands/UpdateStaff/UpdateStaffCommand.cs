using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Services;
using IAM.Application.Features.Common.Dtos.UserDtos;
using IAM.Domain.Entities;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace IAM.Application.Features.User.Commands.UpdateStaff;

public class UpdateStaffCommand : IRequest<ApiResponse<bool>>
{
    public Guid UserId { get; }
    public UpdateStaffRequestDto Dto { get; }
    public UpdateStaffCommand(Guid userId, UpdateStaffRequestDto dto)
    {
        UserId = userId;
        Dto = dto;
    }
}

public class UpdateStaffCommandHandler : IRequestHandler<UpdateStaffCommand, ApiResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProfileServiceClient _profileServiceClient;

    public UpdateStaffCommandHandler(
        IUnitOfWork unitOfWork,
        IProfileServiceClient profileServiceClient)
    {
        _unitOfWork = unitOfWork;
        _profileServiceClient = profileServiceClient;
    }

    public async Task<ApiResponse<bool>> Handle(UpdateStaffCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Auth.GetUserById(request.UserId);
        if (user == null)
            throw new ApiException(ResponseError.UserNotFound);

        var existingProfile = await _profileServiceClient.GetProfileSummaryAsync(user.Id, cancellationToken);
        if (existingProfile == null || string.IsNullOrWhiteSpace(existingProfile.Position))
            throw new ApiException(ResponseError.UserNotFranchiseeStaff);

        var dto = request.Dto;

        // Update Email if provided and not taken
        if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != user.Email)
        {
            if (await _unitOfWork.Auth.GetUserBasicByEmailAsync(dto.Email) != null)
                throw new ApiException(ResponseError.UserAlreadyExists);
            user.Email = dto.Email;
        }

        // Update Role if provided
        var effectivePosition = existingProfile.Position;
        if (!string.IsNullOrWhiteSpace(dto.Role))
        {
            var newRoleName = dto.Role.Trim();
            var roleParam = await _unitOfWork.Roles.GetRoleByNameAsync(newRoleName);
            if (roleParam != null)
            {
                // Remove old user role if exists
                var currentUserRole = user.UserRoles.FirstOrDefault();
                if (currentUserRole != null)
                {
                     user.UserRoles.Remove(currentUserRole);
                }

                user.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = roleParam.Id });
                
                effectivePosition = newRoleName;
            }
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Auth.UpdateUser(user);
        await _unitOfWork.SaveChangesAsync();

        var profileUpdated = await _profileServiceClient.UpdateStaffProfileAsync(
            user.Id,
            dto.FullName,
            dto.StoreId,
            effectivePosition,
            cancellationToken);
        if (!profileUpdated)
            throw new ApiException(ResponseError.UserNotFranchiseeStaff);

        return ApiResponse<bool>.Success(true, "Staff updated successfully");
    }
}

