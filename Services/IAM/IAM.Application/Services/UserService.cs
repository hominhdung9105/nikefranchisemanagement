using IAM.Application.Dtos.RoleDtos;
using IAM.Application.Dtos.UserDtos;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Domain.Entities;
using IAM.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IAM.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Auth.GetAllUsersAsync();

            return users.Select(u => new UserResponseDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Status = u.Status.ToString(),
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt,
                Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList()
            }).ToList();
        }

        public async Task ActivateUserAsync(Guid id)
        {
            var user = await _unitOfWork.Auth.GetUserById(id)
                ?? throw new ApiException(ResponseError.NotFoundUser);

            user.Status = UserStatus.Active;
            user.LockoutEnd = null;
            user.FailedLoginAttempts = 0;
            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeactivateUserAsync(Guid id)
        {
            var user = await _unitOfWork.Auth.GetUserById(id)
                ?? throw new ApiException(ResponseError.NotFoundUser);

            user.Status = UserStatus.Inactive;
            user.LockoutEnd = null;
            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task LockUserAsync(Guid id)
        {
            var user = await _unitOfWork.Auth.GetUserById(id)
                ?? throw new ApiException(ResponseError.NotFoundUser);

            user.Status = UserStatus.Locked;
            user.LockoutEnd = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AssignRolesAsync(Guid id, AssignRolesRequestDto request)
        {
            var user = await _unitOfWork.Auth.GetUserById(id)
                ?? throw new ApiException(ResponseError.NotFoundUser);

            if (request.RoleIds.Count == 0)
            {
                return;
            }

            var roles = await _unitOfWork.Roles.GetRolesByIdsAsync(request.RoleIds);
            if (roles.Count != request.RoleIds.Count)
            {
                throw new ApiException(ResponseError.NotFoundRole);
            }

            var existingRoleIds = new HashSet<Guid>(user.UserRoles.Select(ur => ur.RoleId));
            foreach (var role in roles)
            {
                if (existingRoleIds.Add(role.Id))
                {
                    user.UserRoles.Add(new UserRole
                    {
                        UserId = user.Id,
                        RoleId = role.Id
                    });
                }
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<StaffUserResponseDto>> GetStaffByStoresAsync(List<Guid> storeIds, string? role = null)
        {
            var users = await _unitOfWork.Auth.GetAllUsersAsync();

            var staffUsers = users
                .Where(u => u.StaffProfile != null && storeIds.Contains(u.StaffProfile.StoreId))
                .ToList();

            // Filter by role if specified
            if (!string.IsNullOrWhiteSpace(role))
            {
                staffUsers = staffUsers
                    .Where(u => u.UserRoles.Any(ur => ur.Role.Name.Equals(role, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            return staffUsers.Select(u => new StaffUserResponseDto
            {
                UserId = u.Id,
                Username = u.Username,
                Email = u.Email,
                Status = u.Status.ToString(),
                StoreId = u.StaffProfile!.StoreId,
                Position = u.StaffProfile.Position.ToString(),
                Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList(),
                CreatedAt = u.CreatedAt
            }).ToList();
        }
    }
}
