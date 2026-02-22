using IAM.Application.Dtos.RoleDtos;
using IAM.Application.Dtos.PermissionDtos;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IAM.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RoleResponseDto> CreateRoleAsync(CreateRoleRequestDto request)
        {
            var role = new Role
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Roles.AddRoleAsync(role);
            await _unitOfWork.SaveChangesAsync();

            return new RoleResponseDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            };
        }

        public async Task AssignPermissionsAsync(Guid roleId, AssignPermissionsRequestDto request)
        {
            var role = await _unitOfWork.Roles.GetRoleByIdAsync(roleId)
                ?? throw new ApiException(ResponseError.NotFoundRole);

            if (request.PermissionIds.Count == 0)
            {
                return;
            }

            var permissions = await _unitOfWork.Roles.GetPermissionsByIdsAsync(request.PermissionIds);
            if (permissions.Count != request.PermissionIds.Count)
            {
                throw new ApiException(ResponseError.NotFoundPermission);
            }

            var existingPermissionIds = new HashSet<Guid>(role.RolePermissions.Select(rp => rp.PermissionId));
            foreach (var permission in permissions)
            {
                if (existingPermissionIds.Add(permission.Id))
                {
                    role.RolePermissions.Add(new RolePermission
                    {
                        RoleId = role.Id,
                        PermissionId = permission.Id
                    });
                }
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<RoleWithPermissionsResponseDto> GetRoleWithPermissionsAsync(Guid roleId)
        {
            var role = await _unitOfWork.Roles.GetRoleByIdAsync(roleId)
                ?? throw new ApiException(ResponseError.NotFoundRole);

            return new RoleWithPermissionsResponseDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
                Permissions = role.RolePermissions.Select(rp => new PermissionResponseDto
                {
                    Id = rp.PermissionId,
                    Code = rp.Permission.Code,
                    Description = rp.Permission.Description,
                    CreatedAt = rp.Permission.CreatedAt
                }).ToList()
            };
        }

        public async Task RemovePermissionFromRoleAsync(Guid roleId, Guid permissionId)
        {
            var role = await _unitOfWork.Roles.GetRoleByIdAsync(roleId)
                ?? throw new ApiException(ResponseError.NotFoundRole);

            var rolePermission = role.RolePermissions.FirstOrDefault(rp => rp.PermissionId == permissionId);
            if (rolePermission == null)
            {
                throw new ApiException(ResponseError.NotFoundPermission);
            }

            role.RolePermissions.Remove(rolePermission);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
