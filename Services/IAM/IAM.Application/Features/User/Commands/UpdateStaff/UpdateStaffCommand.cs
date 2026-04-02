using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.UserDtos;
using IAM.Domain.Entities;
using IAM.Domain.Enums;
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
    public UpdateStaffCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<bool>> Handle(UpdateStaffCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Auth.GetUserById(request.UserId);
        if (user == null)
            throw new ApiException(ResponseError.UserNotFound);

        // Can only update Staff accounts via this endpoint
        var staffProfile = user.StaffProfile;
        if (staffProfile == null)
            throw new ApiException(ResponseError.UserNotFranchiseeStaff);

        var dto = request.Dto;

        if (!string.IsNullOrWhiteSpace(dto.FullName))
        {
            staffProfile.FullName = dto.FullName.Trim();
        }

        // Update Email if provided and not taken
        if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != user.Email)
        {
            if (await _unitOfWork.Auth.GetUserBasicByEmailAsync(dto.Email) != null)
                throw new ApiException(ResponseError.UserAlreadyExists);
            user.Email = dto.Email;
        }

        // Update StoreId if provided
        if (dto.StoreId.HasValue)
        {
            staffProfile.StoreId = dto.StoreId.Value;
        }

        // Update Role if provided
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
                
                if (Enum.TryParse<StaffPosition>(newRoleName, true, out var pos))
                {
                    staffProfile.Position = pos;
                }
            }
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Auth.UpdateUser(user);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Success(true, "Staff updated successfully");
    }
}

