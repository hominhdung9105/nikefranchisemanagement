using Microsoft.EntityFrameworkCore;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Infrastructure.Persistence;

namespace Franchise.Infrastructure.Repositories
{
    public class FranchisePackageRepository : IFranchisePackageRepository
    {
        private readonly FranchiseDbContext _context;

        public FranchisePackageRepository(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FranchisePackage>> GetActivePackagesAsync()
        {
            return await _context.FranchisePackages
                .Where(p => p.IsActive)
                .OrderBy(p => p.MinCapital)
                .ToListAsync();
        }

        public async Task<FranchisePackage?> GetPackageByIdAsync(Guid packageId)
        {
            return await _context.FranchisePackages
                .FirstOrDefaultAsync(p => p.Id == packageId);
        }
    }
}
