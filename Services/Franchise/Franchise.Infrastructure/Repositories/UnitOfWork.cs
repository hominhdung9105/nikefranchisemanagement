using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Franchise.Infrastructure.Repositories
{
    public class UnitOfWork : Application.Interface.Repositories.IUnitOfWork
    {
        private readonly FranchiseDbContext _context;

        public UnitOfWork(FranchiseDbContext context)
        {
            _context = context;
            ConstructionProgress = new ConstructionProgressRepository(_context);
        }

        public IConstructionProgressRepository ConstructionProgress { get; }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
