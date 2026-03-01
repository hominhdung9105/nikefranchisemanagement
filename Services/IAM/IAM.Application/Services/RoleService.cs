using IAM.Application.Dtos.RoleDtos;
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

        public async Task<RoleResponseDto> GetRoleByIdAsync(Guid roleId)
        {
            var role = await _unitOfWork.Roles.GetRoleByIdAsync(roleId)
                ?? throw new ApiException(ResponseError.NotFoundRole);

            return new RoleResponseDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            };
        }

        public async Task<IReadOnlyList<RoleResponseDto>> GetAllRolesAsync()
        {
            var roles = await _unitOfWork.Roles.GetAllRolesAsync();
            return roles.Select(r => new RoleResponseDto
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description
            }).ToList();
        }
    }
}
