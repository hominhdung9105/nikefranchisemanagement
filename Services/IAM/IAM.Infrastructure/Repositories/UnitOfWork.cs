using IAM.Application.Common.Interfaces.Repositories;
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
        private IFranchiseeProfileRepository? _franchiseeProfiles;

        public UnitOfWork(IAMDbContext context)
        {
            _context = context;
        }

        public IAuthRepository Auth => _auth ??= new AuthRepository(_context);

        public IRoleRepository Roles => _roles ??= new RoleRepository(_context);

        public IFranchiseeProfileRepository FranchiseeProfiles
            => _franchiseeProfiles ??= new FranchiseeProfileRepository(_context);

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
