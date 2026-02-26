using Microsoft.EntityFrameworkCore;
using UserProfile.Application.Interfaces;
using UserProfile.Domain.Entities;
using UserProfile.Infrastructure.Persistence;

namespace UserProfile.Infrastructure.Repositories
{
    public sealed class AddressRepository : IAddressRepository
    {
        private readonly UserProfileDbContext _dbContext;

        public AddressRepository(UserProfileDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<Address?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => _dbContext.Addresses.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        public async Task<IReadOnlyList<Address>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
            => await _dbContext.Addresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ThenByDescending(a => a.CreatedAt)
                .ToListAsync(cancellationToken);

        public Task AddAsync(Address address, CancellationToken cancellationToken = default)
            => _dbContext.Addresses.AddAsync(address, cancellationToken).AsTask();

        public void Delete(Address address)
            => _dbContext.Addresses.Remove(address);
    }
}
