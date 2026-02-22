using UserProfile.Application.Interfaces;
using UserProfile.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace UserProfile.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly UserProfileDbContext _context;
        private IUserProfileRepository? _userProfiles;
        private IAddressRepository? _addresses;

        public UnitOfWork(UserProfileDbContext context)
        {
            _context = context;
        }

        public IUserProfileRepository UserProfiles => _userProfiles ??= new UserProfileRepository(_context);
        public IAddressRepository Addresses => _addresses ??= new AddressRepository(_context);

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
