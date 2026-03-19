using IAM.Application.Dtos.RoleDtos;
using IAM.Application.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IAM.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<IReadOnlyList<UserResponseDto>> GetAllUsersAsync();
        Task ActivateUserAsync(Guid id);
        Task DeactivateUserAsync(Guid id);
        Task LockUserAsync(Guid id);
        Task AssignRolesAsync(Guid id, AssignRolesRequestDto request);
        Task<IReadOnlyList<StaffUserResponseDto>> GetStaffByStoresAsync(List<Guid> storeIds, string? role = null);

        // Franchisee quan ly nhan vien
        Task<UserResponseDto> CreateStaffAsync(CreateStaffRequestDto dto);
        Task<IReadOnlyList<StaffUserResponseDto>> GetStaffByFranchiseeAsync(Guid franchiseeId, string? role = null);
    }
}
