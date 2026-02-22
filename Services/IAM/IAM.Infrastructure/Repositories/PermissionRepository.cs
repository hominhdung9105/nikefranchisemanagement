using IAM.Application.Interfaces.Repositories;
using IAM.Domain.Entities;
using IAM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IAM.Infrastructure.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly IAMDbContext _context;

        public PermissionRepository(IAMDbContext context)
        {
            _context = context;
        }

        public async Task AddPermissionAsync(Permission permission)
        {
            await _context.Permissions.AddAsync(permission);
        }

        public async Task<Permission?> GetPermissionByIdAsync(Guid id)
        {
            return await _context.Permissions
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Permission?> GetPermissionByCodeAsync(string code)
        {
            return await _context.Permissions
                .FirstOrDefaultAsync(p => p.Code == code);
        }

        public async Task<IReadOnlyList<Permission>> GetAllPermissionsAsync()
        {
            return await _context.Permissions
                .OrderBy(p => p.Code)
                .ToListAsync();
        }

        public void UpdatePermission(Permission permission)
        {
            _context.Permissions.Update(permission);
        }

        public void DeletePermission(Permission permission)
        {
            _context.Permissions.Remove(permission);
        }
    }
}
