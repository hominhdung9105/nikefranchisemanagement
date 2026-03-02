using IAM.Application.Interfaces.Repositories;
using IAM.Infrastructure.Persistence;
using System;
using System.Threading.Tasks;

namespace IAM.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IAMDbContext _context;
        private IAuthRepository? _auth;
        private IRoleRepository? _roles;
        private IPermissionRepository? _permissions;

        public UnitOfWork(IAMDbContext context)
        {
            _context = context;
        }

        public IAuthRepository Auth => _auth ??= new AuthRepository(_context);

        public IRoleRepository Roles => _roles ??= new RoleRepository(_context);

        public IPermissionRepository Permissions => _permissions ??= new PermissionRepository(_context);

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
