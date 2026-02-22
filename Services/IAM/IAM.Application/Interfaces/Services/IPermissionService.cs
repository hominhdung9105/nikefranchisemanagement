using IAM.Application.Dtos.PermissionDtos;

namespace IAM.Application.Interfaces.Services
{
    public interface IPermissionService
    {
        Task<PermissionResponseDto> CreatePermissionAsync(CreatePermissionRequestDto request);
        Task<PermissionResponseDto> GetPermissionByIdAsync(Guid id);
        Task<IReadOnlyList<PermissionResponseDto>> GetAllPermissionsAsync();
        Task<PermissionResponseDto> UpdatePermissionAsync(Guid id, UpdatePermissionRequestDto request);
        Task DeletePermissionAsync(Guid id);
    }
}
