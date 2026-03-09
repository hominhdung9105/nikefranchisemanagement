using IAM.Application.Dtos.RoleDtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IAM.Application.Interfaces.Services
{
    public interface IRoleService
    {
        Task<RoleResponseDto> CreateRoleAsync(CreateRoleRequestDto request);
        Task<RoleResponseDto> GetRoleByIdAsync(Guid roleId);
        Task<IReadOnlyList<RoleResponseDto>> GetAllRolesAsync();
    }
}
