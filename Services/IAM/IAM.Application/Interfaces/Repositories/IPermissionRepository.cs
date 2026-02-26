using IAM.Domain.Entities;

namespace IAM.Application.Interfaces.Repositories
{
    public interface IPermissionRepository
    {
        Task AddPermissionAsync(Permission permission);
        Task<Permission?> GetPermissionByIdAsync(Guid id);
        Task<Permission?> GetPermissionByCodeAsync(string code);
        Task<IReadOnlyList<Permission>> GetAllPermissionsAsync();
        void UpdatePermission(Permission permission);
        void DeletePermission(Permission permission);
    }
}
